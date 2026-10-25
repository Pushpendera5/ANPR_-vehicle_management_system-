import os
import sys
import json
import time
import threading
import re
from datetime import datetime
import cv2
import numpy as np
from PIL import Image, ImageTk
import tkinter as tk
import customtkinter as ctk

CURRENT_DIR = os.path.dirname(os.path.abspath(__file__))
if CURRENT_DIR not in sys.path:
    sys.path.insert(0, CURRENT_DIR)

from core.camera_stream import RTSPCameraStream
from core.backend_client import BackendClient

# Clean Crisp Light Theme
ctk.set_appearance_mode("Light")
ctk.set_default_color_theme("blue")

class GateCameraClientApp(ctk.CTk):
    def __init__(self):
        super().__init__()

        self.title("VMS 4-Lane Real-Time ANPR Surveillance & Barrier Workstation")
        
        # Responsive default geometry: fits on 720p/768p laptops as well as 1080p+ monitors
        self.geometry("1200x780")
        self.minsize(640, 420)
        try:
            self.state("zoomed")  # Auto-maximize to fill current screen
        except Exception:
            pass
        self.configure(fg_color="#f1f5f9")
        self.protocol("WM_DELETE_WINDOW", self.on_closing)

        exe_dir = os.path.dirname(sys.executable) if getattr(sys, 'frozen', False) else CURRENT_DIR
        candidate_configs = [
            os.path.join(exe_dir, "config", "camera_config.json"),
            os.path.join(CURRENT_DIR, "config", "camera_config.json"),
        ]
        self.config_path = candidate_configs[0]
        for c in candidate_configs:
            if os.path.exists(c):
                self.config_path = c
                break

        self.config = self.load_config()

        self.backend = BackendClient(self.config.get("backend_api_url", "http://localhost:5055"))

        # Snapshot evidence directory (placed next to EXE for easy operator access)
        self.snapshots_dir = os.path.join(exe_dir, "snapshots")
        os.makedirs(self.snapshots_dir, exist_ok=True)

        # AI Engine loaded ASYNCHRONOUSLY so window pops up in <0.5s without freezing
        self.anpr_engine = None
        self.anpr_ready = False

        # Multi-camera streams pool
        self.camera_streams = []
        self.cooldown_seconds = float(self.config.get("cooldown_seconds", 2.0))
        self.same_plate_cooldown = float(self.config.get("same_plate_cooldown", 12.0))
        self.snapshot_hold_seconds = float(self.config.get("snapshot_hold_seconds", 3.5))
        self.resume_timers = {}

        # Track last detected plate and time per camera slot
        self.last_detection_times = {}
        self.last_detected_plates = {}

        # Snapshot Hold State:
        # camera_modes[cam_id] = "LIVE" or "HOLD_SNAPSHOT"
        # frozen_snapshots[cam_id] = numpy array of high-res clicked snapshot with green plate box
        self.camera_modes = {}
        self.frozen_snapshots = {}
        self.verified_tracks = set()  # set of (cam_id, track_id) already verified
        self.track_candidates = {}   # (cam_id, track_id) -> list of candidate detections for voting

        # Active bounding boxes overlay per camera for live mode
        self.active_boxes = {}

        # Build Adaptive 2x2 UI with uniform quadrants
        self.tiles = []
        self._build_adaptive_2x2_ui()
        self.update()

        # Bind resize event for dynamic adaptive font and layout scaling
        self.bind("<Configure>", self._on_window_resize)
        self._last_resize_time = 0

        # Start camera streams
        self._init_all_camera_streams()

        # Multi-threading and resource locks
        self.data_lock = threading.Lock()
        self.engine_lock = threading.Lock()
        self.cam_trackers = {}
        self.next_track_id = 1

        # Load heavy AI Engine (YOLOv8 + LPRNet Master) in background thread
        threading.Thread(target=self._load_anpr_engine_async, daemon=True).start()

        # Dedicated background ANPR scanner threads (1 per camera lane)
        self.anpr_running = True
        self.anpr_threads = []
        for idx in range(4):
            t = threading.Thread(target=self._single_camera_anpr_worker, args=(idx,), daemon=True)
            self.anpr_threads.append(t)
            t.start()

        # Ultra-smooth live video update (30 FPS)
        self.update_video_frame()

        # Clock
        self.update_clock()

        self.protocol("WM_DELETE_WINDOW", self.on_closing)

    def load_config(self):
        if os.path.exists(self.config_path):
            try:
                with open(self.config_path, "r", encoding="utf-8") as f:
                    return json.load(f)
            except Exception as e:
                print(f"[Config] Error loading: {e}")
        return {"cameras": []}

    def _load_anpr_engine_async(self):
        """Loads YOLOv8 and LPRNet neural engine in background thread without freezing the UI startup."""
        try:
            print("[AI Engine] Loading YOLOv8 and 10M-trained LPRNet Master models...")
            from core.anpr_engine import IndianAnprEngine
            onnx_path = os.path.join(CURRENT_DIR, "models", "license_plate_detector.onnx")
            pt_path = os.path.join(CURRENT_DIR, "models", "license_plate_detector.pt")
            model_path = onnx_path if os.path.exists(onnx_path) else pt_path
            engine = IndianAnprEngine(model_path)
            self.anpr_engine = engine
            self.anpr_ready = True
            print("[AI Engine] Ready with Pure LPRNet Neural Recognition Pipeline!")
            self.after(0, lambda: self.lbl_server_status.configure(
                text="● AI ENGINE ONLINE (LPRNet + YOLOv8)",
                fg_color="#dcfce7",
                text_color="#15803d"
            ))
        except Exception as ex:
            print(f"[AI Engine] Error during async load: {ex}")

    def _init_all_camera_streams(self):
        cams = self.config.get("cameras", [])
        for idx, cam in enumerate(cams):
            rtsp = cam.get("rtsp_url", "")
            name = cam.get("camera_name", f"Camera {idx + 1}")
            enabled = cam.get("is_enabled", False)
            stream = RTSPCameraStream(rtsp, name=name, is_enabled=enabled)
            self.camera_streams.append(stream)
            cam_id = idx + 1
            self.camera_modes[cam_id] = "LIVE"
            if enabled:
                stream.start()

    def _build_adaptive_2x2_ui(self):
        # 1. Compact Header Bar
        self.header_frame = ctk.CTkFrame(self, height=34, corner_radius=0, fg_color="#ffffff", border_width=1, border_color="#e2e8f0")
        self.header_frame.pack(side="top", fill="x")

        title_box = ctk.CTkFrame(self.header_frame, fg_color="transparent")
        title_box.pack(side="left", padx=10, pady=3)

        self.lbl_main_title = ctk.CTkLabel(
            title_box,
            text="🛡️ VMS 4-GATE ANPR WORKSTATION",
            font=ctk.CTkFont(family="Segoe UI", size=13, weight="bold"),
            text_color="#0f172a"
        )
        self.lbl_main_title.pack(side="left")

        ctk.CTkLabel(
            title_box,
            text="2x2 MATRIX",
            font=ctk.CTkFont(family="Consolas", size=9, weight="bold"),
            text_color="#0369a1",
            fg_color="#e0f2fe",
            corner_radius=4,
            padx=6,
            pady=2
        ).pack(side="left", padx=8)

        # Right Header Items
        status_box = ctk.CTkFrame(self.header_frame, fg_color="transparent")
        status_box.pack(side="right", padx=10, pady=3)

        self.lbl_server_status = ctk.CTkLabel(
            status_box,
            text="◐ INITIALIZING AI...",
            font=ctk.CTkFont(family="Segoe UI", size=9, weight="bold"),
            text_color="#b45309",
            fg_color="#fef3c7",
            corner_radius=4,
            padx=6,
            pady=2
        )
        self.lbl_server_status.pack(side="left", padx=8)

        self.lbl_clock = ctk.CTkLabel(
            status_box,
            text="--:--:--",
            font=ctk.CTkFont(family="Consolas", size=11, weight="bold"),
            text_color="#475569"
        )
        self.lbl_clock.pack(side="left")

        # 2. Responsive 2x2 Grid Viewport Container with STRICT UNIFORM CELLS
        # uniform="quadrant" forces all 4 camera boxes to remain EXACTLY 50%x50% equal at all times!
        self.grid_container = ctk.CTkFrame(self, fg_color="#f1f5f9")
        self.grid_container.pack(side="top", fill="both", expand=True, padx=4, pady=4)

        self.grid_container.grid_rowconfigure(0, weight=1, uniform="quadrant")
        self.grid_container.grid_rowconfigure(1, weight=1, uniform="quadrant")
        self.grid_container.grid_columnconfigure(0, weight=1, uniform="quadrant")
        self.grid_container.grid_columnconfigure(1, weight=1, uniform="quadrant")

        cams = self.config.get("cameras", [])

        # Build exactly 4 quadrants (2 rows x 2 columns)
        for idx in range(4):
            cam = cams[idx] if idx < len(cams) else {}
            cam_name = cam.get("camera_name", f"Camera {idx+1}").upper()
            cam_ip = cam.get("camera_ip", "N/A")
            direction = cam.get("direction", "IN")
            cam_id = idx + 1

            row = idx // 2
            col = idx % 2

            # Adaptive Card Container with rigid 3-Row Grid
            tile_card = ctk.CTkFrame(
                self.grid_container,
                fg_color="#ffffff",
                corner_radius=6,
                border_width=2,
                border_color="#cbd5e1"
            )
            tile_card.grid(row=row, column=col, padx=3, pady=3, sticky="nsew")

            # Rigid Grid:
            # Row 0: Header (fixed weight 0)
            # Row 1: Video Viewport (weight 1, expands)
            # Row 2: Number Plate Box (fixed weight 0, LOCKED AT BOTTOM)
            tile_card.grid_rowconfigure(0, weight=0)
            tile_card.grid_rowconfigure(1, weight=1)
            tile_card.grid_rowconfigure(2, weight=0)
            tile_card.grid_columnconfigure(0, weight=1)

            # --- Row 0: Tile Header Bar ---
            tile_header = ctk.CTkFrame(tile_card, height=24, fg_color="#f8fafc", corner_radius=4)
            tile_header.grid(row=0, column=0, sticky="ew", padx=3, pady=(3, 1))

            lbl_title = ctk.CTkLabel(
                tile_header,
                text=f"LANE {idx+1} • {cam_name} [{direction}]",
                font=ctk.CTkFont(family="Segoe UI", size=10, weight="bold"),
                text_color="#0f172a"
            )
            lbl_title.pack(side="left", padx=6, pady=1)

            lbl_status = ctk.CTkLabel(
                tile_header,
                text="INITIALIZING",
                font=ctk.CTkFont(family="Segoe UI", size=8, weight="bold"),
                text_color="#64748b",
                fg_color="#e2e8f0",
                corner_radius=3,
                padx=6,
                pady=1
            )
            lbl_status.pack(side="right", padx=6, pady=1)

            # --- Row 1: Video / Frozen Snapshot Viewport ---
            video_box = ctk.CTkFrame(tile_card, fg_color="#0b0f17", corner_radius=4)
            video_box.grid(row=1, column=0, sticky="nsew", padx=3, pady=1)
            video_box.pack_propagate(False)

            lbl_video = tk.Label(video_box, bg="#0b0f17", bd=0, highlightthickness=0)
            lbl_video.pack(fill="both", expand=True)

            # --- Row 2: ADAPTIVE NUMBER PLATE BOX (LOCKED AT BOTTOM, NEVER HIDDEN) ---
            footer = ctk.CTkFrame(tile_card, fg_color="#f8fafc", corner_radius=4, border_width=1, border_color="#e2e8f0")
            footer.grid(row=2, column=0, sticky="ew", padx=3, pady=(1, 3))

            # Main Plate Row
            row_plate = ctk.CTkFrame(footer, fg_color="transparent")
            row_plate.pack(fill="x", padx=4, pady=(3, 1))

            # Plate Box Container
            plate_box = ctk.CTkFrame(
                row_plate,
                fg_color="#ffffff",
                corner_radius=4,
                border_width=2,
                border_color="#cbd5e1"
            )
            plate_box.pack(side="left", fill="x", expand=True, padx=(0, 6))

            # [IND] Flag Tag
            ind_tag = ctk.CTkFrame(plate_box, width=32, height=30, corner_radius=3, fg_color="#0284c7")
            ind_tag.pack_propagate(False)
            ind_tag.pack(side="left", padx=2, pady=2)

            lbl_ind_text = ctk.CTkLabel(
                ind_tag,
                text="IND",
                font=ctk.CTkFont(family="Arial", size=9, weight="bold"),
                text_color="#ffffff"
            )
            lbl_ind_text.pack(expand=True)

            # Scanned Number Text
            lbl_plate_number = ctk.CTkLabel(
                plate_box,
                text="STANDBY • SCANNING",
                font=ctk.CTkFont(family="Consolas", size=17, weight="bold"),
                text_color="#94a3b8"
            )
            lbl_plate_number.pack(side="left", padx=6, pady=2)

            # Decision Badge on Right
            lbl_decision = ctk.CTkLabel(
                row_plate,
                text="STANDBY",
                font=ctk.CTkFont(family="Segoe UI", size=10, weight="bold"),
                text_color="#64748b",
                fg_color="#e2e8f0",
                corner_radius=4,
                padx=8,
                pady=4
            )
            lbl_decision.pack(side="right")

            # Sub-row: Telemetry & Vehicle Owner Information
            row_sub = ctk.CTkFrame(footer, fg_color="transparent")
            row_sub.pack(fill="x", padx=6, pady=(0, 2))

            lbl_details = ctk.CTkLabel(
                row_sub,
                text="Owner: None • Registered: -- • Barrier: Armed",
                font=ctk.CTkFont(family="Segoe UI", size=9),
                text_color="#475569"
            )
            lbl_details.pack(side="left")

            lbl_time = ctk.CTkLabel(
                row_sub,
                text="Ready • --:--:--",
                font=ctk.CTkFont(family="Consolas", size=8),
                text_color="#94a3b8"
            )
            lbl_time.pack(side="right")

            self.tiles.append({
                "card": tile_card,
                "video_box": video_box,
                "lbl_video": lbl_video,
                "lbl_status": lbl_status,
                "plate_box": plate_box,
                "ind_tag": ind_tag,
                "lbl_ind_text": lbl_ind_text,
                "lbl_plate_number": lbl_plate_number,
                "lbl_decision": lbl_decision,
                "lbl_details": lbl_details,
                "lbl_time": lbl_time,
                "cam_name": cam_name,
                "cam_ip": cam_ip,
                "cam_id": cam_id,
                "direction": direction,
                "current_photo": None
            })

    def _on_window_resize(self, event):
        """Dynamically adjusts font sizes when user resizes or maximizes window."""
        now = time.time()
        if now - self._last_resize_time < 0.15:
            return
        self._last_resize_time = now

        win_w = self.winfo_width()
        win_h = self.winfo_height()

        if win_w < 1100 or win_h < 700:
            plate_size = 14
            dec_size = 9
            det_size = 8
        elif win_w > 1600:
            plate_size = 21
            dec_size = 11
            det_size = 10
        else:
            plate_size = 17
            dec_size = 10
            det_size = 9

        for tile in self.tiles:
            try:
                tile["lbl_plate_number"].configure(font=ctk.CTkFont(family="Consolas", size=plate_size, weight="bold"))
                tile["lbl_decision"].configure(font=ctk.CTkFont(family="Segoe UI", size=dec_size, weight="bold"))
                tile["lbl_details"].configure(font=ctk.CTkFont(family="Segoe UI", size=det_size))
            except Exception:
                pass

    def _render_placeholder(self, title, subtitle, ip_addr, w, h):
        """Creates a crisp surveillance placeholder filling the exact box dimensions."""
        w = max(50, w)
        h = max(50, h)
        canvas = np.zeros((h, w, 3), dtype=np.uint8)
        canvas[:] = (24, 20, 16)

        step = max(30, min(50, w // 12))
        for x in range(0, w, step):
            cv2.line(canvas, (x, 0), (x, h), (36, 30, 24), 1)
        for y in range(0, h, step):
            cv2.line(canvas, (0, y), (w, y), (36, 30, 24), 1)

        cv2.rectangle(canvas, (4, 4), (w - 4, h - 4), (55, 45, 35), 1)

        b_len = min(20, max(6, w // 10), max(6, h // 10))
        c_color = (233, 165, 14)
        # Top-left bracket
        cv2.line(canvas, (10, 10), (10 + b_len, 10), c_color, 2)
        cv2.line(canvas, (10, 10), (10, 10 + b_len), c_color, 2)
        # Top-right bracket
        cv2.line(canvas, (w - 10, 10), (w - 10 - b_len, 10), c_color, 2)
        cv2.line(canvas, (w - 10, 10), (w - 10, 10 + b_len), c_color, 2)
        # Bottom-left bracket
        cv2.line(canvas, (10, h - 10), (10 + b_len, h - 10), c_color, 2)
        cv2.line(canvas, (10, h - 10), (10, h - 10 - b_len), c_color, 2)
        # Bottom-right bracket
        cv2.line(canvas, (w - 10, h - 10), (w - 10 - b_len, h - 10), c_color, 2)
        cv2.line(canvas, (w - 10, h - 10), (w - 10, h - 10 - b_len), c_color, 2)

        cx, cy = w // 2, h // 2
        font = cv2.FONT_HERSHEY_SIMPLEX

        t_scale = 0.52 if w > 420 else 0.40
        (tw, th), _ = cv2.getTextSize(title, font, t_scale, 2)
        cv2.putText(canvas, title, (cx - tw // 2, cy - 10), font, t_scale, (241, 245, 249), 2, cv2.LINE_AA)

        s_scale = 0.38 if w > 420 else 0.30
        color = (148, 163, 184)
        if "live" in subtitle.lower():
            color = (34, 197, 94)
        elif "offline" in subtitle.lower() or "check" in subtitle.lower():
            color = (68, 68, 239)
        elif "connecting" in subtitle.lower():
            color = (11, 189, 245)

        (sw, sh), _ = cv2.getTextSize(subtitle, font, s_scale, 1)
        cv2.putText(canvas, subtitle, (cx - sw // 2, cy + 14), font, s_scale, color, 1, cv2.LINE_AA)

        if ip_addr and ip_addr != "N/A":
            ip_str = f"Target IP: {ip_addr}"
            (iw, ih), _ = cv2.getTextSize(ip_str, font, 0.32, 1)
            cv2.putText(canvas, ip_str, (cx - iw // 2, cy + 34), font, 0.32, (148, 163, 184), 1, cv2.LINE_AA)

        return canvas

    def _draw_hud_on_frame(self, frame, cam_name, cam_ip, cam_id):
        """Draws fast lightweight CCTV HUD and bounding boxes onto live display frame."""
        h, w = frame.shape[:2]

        cv2.rectangle(frame, (0, 0), (w, 22), (10, 15, 25), -1)

        cv2.circle(frame, (10, 11), 3, (0, 0, 255), -1)
        cv2.putText(frame, f"REC  {cam_name}", (18, 15), cv2.FONT_HERSHEY_SIMPLEX, 0.35, (241, 245, 249), 1, cv2.LINE_AA)

        info_str = f"{cam_ip} • {datetime.now().strftime('%H:%M:%S')}"
        (tw, _), _ = cv2.getTextSize(info_str, cv2.FONT_HERSHEY_SIMPLEX, 0.35, 1)
        cv2.putText(frame, info_str, (w - tw - 6, 15), cv2.FONT_HERSHEY_SIMPLEX, 0.35, (203, 213, 225), 1, cv2.LINE_AA)

        now = time.time()
        with self.data_lock:
            boxes = list(self.active_boxes.get(cam_id, []))
        valid_boxes = []

        for box in boxes:
            x1, y1, x2, y2, plate_text, conf, expire = box
            if now < expire:
                valid_boxes.append(box)
                box_w = x2 - x1
                box_h = y2 - y1
                b_len = min(14, max(4, box_w // 4), max(4, box_h // 4))

                hud_color = (0, 255, 128)
                cv2.line(frame, (x1, y1), (x1 + b_len, y1), hud_color, 2)
                cv2.line(frame, (x1, y1), (x1, y1 + b_len), hud_color, 2)
                cv2.line(frame, (x2, y1), (x2 - b_len, y1), hud_color, 2)
                cv2.line(frame, (x2, y1), (x2, y1 + b_len), hud_color, 2)
                cv2.line(frame, (x1, y2), (x1 + b_len, y2), hud_color, 2)
                cv2.line(frame, (x1, y2), (x1, y2 - b_len), hud_color, 2)
                cv2.line(frame, (x2, y2), (x2 - b_len, y2), hud_color, 2)
                cv2.line(frame, (x2, y2), (x2, y2 - b_len), hud_color, 2)

                hud_label = f" {plate_text} "
                (lw, lh), _ = cv2.getTextSize(hud_label, cv2.FONT_HERSHEY_SIMPLEX, 0.45, 1)
                tag_y1 = max(24, y1 - lh - 4)
                cv2.rectangle(frame, (x1, tag_y1), (x1 + lw + 4, tag_y1 + lh + 4), (10, 15, 25), -1)
                cv2.rectangle(frame, (x1, tag_y1), (x1 + lw + 4, tag_y1 + lh + 4), hud_color, 1)
                cv2.putText(frame, hud_label, (x1 + 2, tag_y1 + lh), cv2.FONT_HERSHEY_SIMPLEX, 0.45, (255, 255, 255), 1, cv2.LINE_AA)

        with self.data_lock:
            self.active_boxes[cam_id] = valid_boxes
        return frame

    def _create_auto_zoomed_enhanced_plate_snap(self, frame, plate_box, target_width=720):
        """
        Intelligent Distance-Aware Auto-Zoom, Framing & Super-Resolution Enhancement Engine:
        - Distance Auto-Adjustment: Inversely scales padding based on plate size in sensor.
          If vehicle is far away, adds wider bumper context so crop is not an isolated tiny sliver.
          If vehicle is close, frames cleanly with balanced margins.
        - High-Fidelity Auto-Zoom: Upscales or downscales cleanly to standardized HD width (default 720px)
          using Lanczos4 super-resolution interpolation.
        - Adaptive Optical Contrast Enhancement: LAB Lightness channel histogram stretching + CLAHE
          to make embossed characters pop out against harsh daylight or night IR glare.
        - Unsharp Masking: Boosts character stroke high frequencies for razor-sharp legibility.
        - Clean Evidence Bezel: Sleek dark border for professional CCTV evidence presentation.
        """
        if frame is None or frame.size == 0 or plate_box is None:
            return frame

        h_full, w_full = frame.shape[:2]
        fx1, fy1, fx2, fy2 = plate_box

        fx1, fx2 = min(fx1, fx2), max(fx1, fx2)
        fy1, fy2 = min(fy1, fy2), max(fy1, fy2)

        fx1 = max(0, min(w_full - 1, int(fx1)))
        fy1 = max(0, min(h_full - 1, int(fy1)))
        fx2 = max(fx1 + 1, min(w_full, int(fx2)))
        fy2 = max(fy1 + 1, min(h_full, int(fy2)))

        pw = max(1, fx2 - fx1)
        ph = max(1, fy2 - fy1)

        # 1. Distance-Aware Context Padding:
        # Far vehicles (pw < 140px): 25-35% context so surrounding vehicle details (grille/bumper) are preserved
        # Close vehicles (pw > 320px): 10-14% sleek context
        pad_ratio_x = max(0.10, min(0.35, 45.0 / max(30.0, float(pw))))
        pad_ratio_y = max(0.12, min(0.40, 48.0 / max(20.0, float(ph))))

        pad_x = int(pw * pad_ratio_x)
        pad_y = int(ph * pad_ratio_y)

        crop_x1 = max(0, fx1 - pad_x)
        crop_y1 = max(0, fy1 - pad_y)
        crop_x2 = min(w_full, fx2 + pad_x)
        crop_y2 = min(h_full, fy2 + pad_y)

        raw_crop = frame[crop_y1:crop_y2, crop_x1:crop_x2]
        if raw_crop.size == 0:
            return frame

        ch, cw = raw_crop.shape[:2]

        # 2. Standardized High-Definition Target Resolution (Auto-Zoom)
        target_w = max(480, int(target_width))
        zoom_scale = target_w / float(cw)
        target_h = max(110, int(ch * zoom_scale))

        if zoom_scale > 1.0:
            zoomed = cv2.resize(raw_crop, (target_w, target_h), interpolation=cv2.INTER_LANCZOS4)
        else:
            zoomed = cv2.resize(raw_crop, (target_w, target_h), interpolation=cv2.INTER_AREA)

        # 3. Dynamic Optical Contrast & Lighting Normalization (LAB Space CLAHE)
        lab = cv2.cvtColor(zoomed, cv2.COLOR_BGR2LAB)
        l, a, b = cv2.split(lab)

        l_median = float(np.median(l))
        p5 = float(np.percentile(l, 5))
        p95 = float(np.percentile(l, 95))

        if (p95 - p5) > 20:
            stretched_l = np.clip((l.astype(np.float32) - p5) * (255.0 / (p95 - p5)), 0, 255).astype(np.uint8)
        else:
            stretched_l = l

        clip_limit = 2.4 if (80 < l_median < 180) else 1.8
        clahe = cv2.createCLAHE(clipLimit=clip_limit, tileGridSize=(8, 8))
        enhanced_l = clahe.apply(stretched_l)

        enhanced_lab = cv2.merge([enhanced_l, a, b])
        enhanced_bgr = cv2.cvtColor(enhanced_lab, cv2.COLOR_LAB2BGR)

        # 4. Unsharp Masking (Embossed Character Contour Sharpening)
        gaussian = cv2.GaussianBlur(enhanced_bgr, (0, 0), sigmaX=1.5)
        sharpened = cv2.addWeighted(enhanced_bgr, 1.35, gaussian, -0.35, 0)
        enhanced_plate = np.clip(sharpened, 0, 255).astype(np.uint8)

        # 5. Clean Evidence Bezel / Border (Surveillance Quality Polish)
        bordered = cv2.copyMakeBorder(
            enhanced_plate,
            top=3, bottom=3, left=3, right=3,
            borderType=cv2.BORDER_CONSTANT,
            value=[15, 23, 42]
        )

        return bordered

    def _prepare_frozen_snapshot_frame(self, frame, box, plate_text, cam_name, cam_ip, enhanced_plate=None):
        """
        Creates a high-resolution, crystal-clear evidence snapshot with green brackets, watermark,
        and an ultra-sharp Auto-Focused HD Plate inset card in the top-right corner!
        """
        snap = frame.copy()
        h, w = snap.shape[:2]

        # Top evidence banner
        bar_h = max(28, int(h * 0.05))
        cv2.rectangle(snap, (0, 0), (w, bar_h), (15, 23, 42), -1)

        cv2.circle(snap, (14, bar_h // 2), 5, (0, 255, 128), -1)
        evidence_text = f"EVIDENCE CAPTURED • {cam_name} • {datetime.now().strftime('%d-%b-%Y %I:%M:%S %p')}"
        cv2.putText(snap, evidence_text, (26, int(bar_h * 0.7)), cv2.FONT_HERSHEY_SIMPLEX, 0.55, (241, 245, 249), 1, cv2.LINE_AA)

        # Draw green bounding box around number plate on the photo
        if box is not None:
            bx1, by1, bx2, by2 = box
            hud_color = (0, 255, 128)
            cv2.rectangle(snap, (bx1, by1), (bx2, by2), hud_color, 3)

            # High-visibility plate tag directly on the photo
            hud_label = f" {plate_text} "
            (lw, lh), _ = cv2.getTextSize(hud_label, cv2.FONT_HERSHEY_SIMPLEX, 0.85, 2)
            tag_y1 = max(bar_h + 4, by1 - lh - 10)
            cv2.rectangle(snap, (bx1, tag_y1), (bx1 + lw + 8, tag_y1 + lh + 10), (15, 23, 42), -1)
            cv2.rectangle(snap, (bx1, tag_y1), (bx1 + lw + 8, tag_y1 + lh + 10), hud_color, 2)
            cv2.putText(snap, hud_label, (bx1 + 4, tag_y1 + lh + 4), cv2.FONT_HERSHEY_SIMPLEX, 0.85, (255, 255, 255), 2, cv2.LINE_AA)

        # Ultra-Clean Auto-Enhanced Zoomed Inset Card in Top-Right
        if enhanced_plate is not None and enhanced_plate.size > 0:
            try:
                eh, ew = enhanced_plate.shape[:2]
                inset_w = max(200, int(w * 0.28))
                scale = inset_w / float(ew)
                inset_h = int(eh * scale)
                
                if inset_h > int(h * 0.32):
                    inset_h = int(h * 0.32)
                    inset_w = int(ew * (inset_h / float(eh)))
                    
                resized_inset = cv2.resize(enhanced_plate, (inset_w, inset_h), interpolation=cv2.INTER_CUBIC)
                
                pos_x1 = w - inset_w - 12
                pos_y1 = bar_h + 10
                pos_x2 = pos_x1 + inset_w
                pos_y2 = pos_y1 + inset_h
                
                # Dark badge backing with high-visibility neon border
                cv2.rectangle(snap, (pos_x1 - 3, pos_y1 - 20), (pos_x2 + 3, pos_y2 + 3), (15, 23, 42), -1)
                cv2.rectangle(snap, (pos_x1 - 3, pos_y1 - 20), (pos_x2 + 3, pos_y2 + 3), (0, 255, 128), 2)
                cv2.putText(snap, "AUTOFOCUS HD PLATE", (pos_x1 + 4, pos_y1 - 6), cv2.FONT_HERSHEY_SIMPLEX, 0.36, (0, 255, 128), 1, cv2.LINE_AA)
                snap[pos_y1:pos_y2, pos_x1:pos_x2] = resized_inset
            except Exception as e:
                pass

        return snap

    def update_video_frame(self):
        """
        Ultra-low latency rendering loop running at smooth ~30 FPS.
        If a vehicle was scanned: displays the FROZEN SNAPSHOT until the next vehicle arrives!
        If idle: displays the continuous LIVE stream.
        Zero black screen on sides.
        """
        try:
            for idx, tile in enumerate(self.tiles):
                box = tile["video_box"]
                vw = box.winfo_width()
                vh = box.winfo_height()

                if vw <= 50 or vh <= 50:
                    continue

                cam_id = tile["cam_id"]
                cam_name = tile["cam_name"]
                cam_ip = tile["cam_ip"]
                stream = self.camera_streams[idx] if idx < len(self.camera_streams) else None

                # 1. Check if this camera is currently holding a FROZEN SNAPSHOT
                is_held = False
                frozen_img = None
                last_plate = "VEHICLE"
                with self.data_lock:
                    if self.camera_modes.get(cam_id) == "HOLD_SNAPSHOT" and cam_id in self.frozen_snapshots:
                        is_held = True
                        frozen_img = self.frozen_snapshots[cam_id]
                        last_plate = self.last_detected_plates.get(cam_id, "VEHICLE")

                if is_held and frozen_img is not None:
                    display_img = cv2.resize(frozen_img, (vw, vh), interpolation=cv2.INTER_LINEAR)
                    tile["lbl_status"].configure(text=f"📸 {last_plate} (HOLD)", text_color="#0369a1", fg_color="#e0f2fe")

                # 2. Otherwise display LIVE Stream
                elif stream and stream.is_connected:
                    frame = stream.get_display_frame()
                    if frame is not None:
                        display_img = frame.copy()
                        display_img = self._draw_hud_on_frame(display_img, cam_name, cam_ip, cam_id)
                        display_img = cv2.resize(display_img, (vw, vh), interpolation=cv2.INTER_LINEAR)
                        tile["lbl_status"].configure(text="● LIVE (30 FPS)", text_color="#15803d", fg_color="#dcfce7")
                    else:
                        display_img = self._render_placeholder(cam_name, f"Status: {stream.status}", cam_ip, vw, vh)
                        tile["lbl_status"].configure(text="◐ CONNECTING", text_color="#b45309", fg_color="#fef3c7")
                else:
                    status_text = stream.status if stream else "Not Configured"
                    placeholder_key = (cam_name, status_text, cam_ip, vw, vh)
                    if tile.get("placeholder_key") == placeholder_key and tile.get("current_photo") is not None:
                        continue
                    display_img = self._render_placeholder(cam_name, f"Status: {status_text}", cam_ip, vw, vh)
                    tile["placeholder_key"] = placeholder_key
                    if "disabled" in status_text.lower():
                        tile["lbl_status"].configure(text="○ DISABLED", text_color="#64748b", fg_color="#e2e8f0")
                    else:
                        tile["lbl_status"].configure(text="✕ OFFLINE", text_color="#b91c1c", fg_color="#fee2e2")

                # Clear placeholder key if camera is showing active video
                if is_held or (stream and stream.is_connected):
                    tile["placeholder_key"] = None

                # Fast direct C-level PhotoImage blit onto tk.Label
                rgb = cv2.cvtColor(display_img, cv2.COLOR_BGR2RGB)
                img = Image.fromarray(rgb)
                photo = ImageTk.PhotoImage(image=img)

                tile["lbl_video"].configure(image=photo)
                tile["current_photo"] = photo

        except Exception as ex:
            print(f"[Video Loop] Error: {ex}")
        finally:
            self.after(35, self.update_video_frame)

    def _assign_local_track_id(self, cam_id, box, now):
        """
        Isolated Per-Camera IoU Tracker:
        Prevents Kalman/ByteTrack state collisions across interleaved camera feeds.
        Tracks vehicles within each individual camera lane smoothly with 0 state pollution.
        """
        bx1, by1, bx2, by2 = box
        bw = max(0, bx2 - bx1)
        bh = max(0, by2 - by1)
        b_area = float(bw * bh)
        if b_area <= 0:
            return 0

        with self.data_lock:
            cam_tracks = self.cam_trackers.setdefault(cam_id, [])
            # Prune tracks older than 2.5s
            cam_tracks[:] = [t for t in cam_tracks if (now - t['last_seen']) <= 2.5]

            best_track_id = None
            best_iou = 0.0

            for t in cam_tracks:
                tx1, ty1, tx2, ty2 = t['box']
                ix1 = max(bx1, tx1)
                iy1 = max(by1, ty1)
                ix2 = min(bx2, tx2)
                iy2 = min(by2, ty2)
                iw = max(0, ix2 - ix1)
                ih = max(0, iy2 - iy1)
                inter_area = float(iw * ih)
                t_area = float((tx2 - tx1) * (ty2 - ty1))
                union = b_area + t_area - inter_area
                iou = inter_area / union if union > 0 else 0.0
                bcx, bcy = (bx1 + bx2) / 2.0, (by1 + by2) / 2.0
                tcx, tcy = (tx1 + tx2) / 2.0, (ty1 + ty2) / 2.0
                dist = ((bcx - tcx)**2 + (bcy - tcy)**2) ** 0.5
                
                # Match by robust IoU or tight spatial continuity scaled to plate size
                # Reject box size jumps > 2.5x to prevent merging adjacent/following vehicles
                area_ratio = b_area / max(1.0, t_area)
                max_dim = max(bw, bh)
                if (iou > 0.20 or (iou > 0.05 and dist < max_dim * 1.0)) and (0.4 <= area_ratio <= 2.5):
                    if iou > best_iou or best_track_id is None:
                        best_iou = max(iou, 0.20)
                        best_track_id = t['track_id']

            if best_track_id is None:
                best_track_id = self.next_track_id
                self.next_track_id += 1

            updated = False
            for t in cam_tracks:
                if t['track_id'] == best_track_id:
                    t['box'] = box
                    t['last_seen'] = now
                    updated = True
                    break
            if not updated:
                cam_tracks.append({'track_id': best_track_id, 'box': box, 'last_seen': now})

            return best_track_id

    def _single_camera_anpr_worker(self, idx):
        """
        Dedicated ANPR Worker Thread per Camera Stream:
        - 100% independent execution (Camera 1 never starves Cameras 2, 3, or 4).
        - AI Engine calls protected with engine_lock for thread-safe PyTorch inference.
        - Shared dictionary updates protected with data_lock.
        - Frame sequence deduplication: prevents re-processing the same cached frame.
        """
        cams = self.config.get("cameras", [])
        last_frame_seq = 0

        while self.anpr_running:
            if not self.anpr_ready or self.anpr_engine is None:
                time.sleep(0.3)
                continue

            if idx >= len(self.camera_streams):
                time.sleep(1.0)
                continue

            stream = self.camera_streams[idx]
            if not stream.is_enabled or not stream.is_connected:
                time.sleep(0.5)
                continue

            # Retrieve frame with sequence counter to avoid re-evaluating the exact same image
            frame, frame_seq = stream.get_latest_frame_with_seq()
            if frame is None or frame_seq == last_frame_seq:
                time.sleep(0.04)
                continue
            last_frame_seq = frame_seq

            cam_info = cams[idx] if idx < len(cams) else {}
            cam_id = cam_info.get("camera_id", idx + 1)
            cam_name = cam_info.get("camera_name", f"Camera {cam_id}")
            cam_ip = cam_info.get("camera_ip", "192.168.1.188")
            direction = cam_info.get("direction", "IN")

            with self.data_lock:
                is_held = self.camera_modes.get(cam_id) == "HOLD_SNAPSHOT"
            if is_held:
                time.sleep(0.08)
                continue

            now_cleanup = time.time()
            with self.data_lock:
                stale_keys = [
                    k for k, v in list(self.track_candidates.items())
                    if k[0] == cam_id and (not v or (now_cleanup - (v[-1]["time"] if isinstance(v[-1], dict) else v[-1][-1])) > 3.0)
                ]
                for k in stale_keys:
                    self.track_candidates.pop(k, None)

            t_start = time.time()
            try:
                h_full, w_full = frame.shape[:2]
                target_w = 640
                scale = target_w / float(w_full)
                small_for_yolo = cv2.resize(frame, (target_w, int(h_full * scale)), interpolation=cv2.INTER_LINEAR)

                cfg_yolo_conf = float(self.config.get("yolo_detection_confidence", 0.15))
                cfg_ocr_conf = float(self.config.get("ocr_confidence_threshold", 0.25))
                cfg_pad_ratio = float(self.config.get("plate_padding_ratio", 0.04))

                with self.engine_lock:
                    plate_detections = self.anpr_engine.track_plates(small_for_yolo, det_conf=cfg_yolo_conf)

                if not plate_detections:
                    time.sleep(0.08)
                    continue

                plate_detections.sort(key=lambda d: d["conf"], reverse=True)
                now = time.time()

                for det in plate_detections[:2]:
                    box_on_small = det["box_small"]
                    det_conf = det["conf"]
                    track_id = det.get("track_id", 0)
                    if track_id <= 0:
                        track_id = self._assign_local_track_id(cam_id, box_on_small, now)

                    with self.data_lock:
                        if track_id > 0 and (cam_id, track_id) in self.verified_tracks:
                            continue

                    bx1, by1, bx2, by2 = box_on_small
                    with self.data_lock:
                        self.active_boxes[cam_id] = [(
                            int(bx1), int(by1), int(bx2), int(by2),
                            f"ID {track_id}" if track_id > 0 else "SCANNING...", det_conf, now + 1.5
                        )]

                    fx1 = int(bx1 / scale)
                    fy1 = int(by1 / scale)
                    fx2 = int(bx2 / scale)
                    fy2 = int(by2 / scale)
                    full_box = (fx1, fy1, fx2, fy2)

                    # Camera OSD & Timestamp Shield:
                    # Only filter out the extreme top header edge where camera clock resides:
                    rel_fy1 = fy1 / float(h_full)
                    rel_fx1 = fx1 / float(w_full)
                    rel_fy2 = fy2 / float(h_full)
                    if rel_fy1 < 0.06 or (rel_fy1 < 0.12 and rel_fx1 > 0.65) or rel_fy2 > 0.98:
                        continue

                    # Distance-aware OCR crop padding: guarantees at least 8px horizontal and 6px vertical
                    # so outer characters (state code/last digit) never get shaved on distant vehicles
                    ocr_pad_x = max(int((fx2 - fx1) * cfg_pad_ratio), 8)
                    ocr_pad_y = max(int((fy2 - fy1) * cfg_pad_ratio), 6)
                    crop_x1 = max(0, fx1 - ocr_pad_x)
                    crop_y1 = max(0, fy1 - ocr_pad_y)
                    crop_x2 = min(w_full, fx2 + ocr_pad_x)
                    crop_y2 = min(h_full, fy2 + ocr_pad_y)

                    snap2_plate_photo = frame[crop_y1:crop_y2, crop_x1:crop_x2]
                    if snap2_plate_photo.size == 0 or snap2_plate_photo.shape[0] < 10 or snap2_plate_photo.shape[1] < 20:
                        continue

                    enhanced_plate_photo = snap2_plate_photo

                    # Safe thread-locked OCR extraction on pristine 5MP high-res crop
                    with self.engine_lock:
                        plate_text, ocr_conf = self.anpr_engine.extract_plate_number(
                            snap2_plate_photo,
                            camera_name=cam_name,
                            track_id=track_id
                        )

                    if plate_text:
                        clean_plate = re.sub(r'[^A-Z0-9]', '', str(plate_text).upper())
                        print(f"[ANPR Lane {cam_id}] 🔤 OCR: '{clean_plate}' (Conf: {ocr_conf:.2f})", flush=True)

                        if len(clean_plate) < 7 or len(clean_plate) > 10:
                            continue
                        is_bh = bool(re.match(r'^[0-9]{2}BH[0-9]{4}[A-Z]{1,2}$', clean_plate))
                        if not is_bh and not clean_plate[-4:].isdigit():
                            continue
                        if ocr_conf < cfg_ocr_conf:
                            continue

                        # 1. Image Quality Assessment (Laplacian Blur Score)
                        gray_crop = cv2.cvtColor(enhanced_plate_photo, cv2.COLOR_BGR2GRAY) if len(enhanced_plate_photo.shape) == 3 else enhanced_plate_photo
                        blur_score = float(cv2.Laplacian(gray_crop, cv2.CV_64F).var())

                        # Reject unusable crops (heavy motion blur or extreme out-of-focus)
                        if blur_score < 8.0:
                            continue

                        # 2. Buffer observation in multi-frame candidate window (5-10 frames)
                        track_key = (cam_id, track_id if track_id > 0 else f"lane_{cam_id}")
                        with self.data_lock:
                            cand_list = self.track_candidates.setdefault(track_key, [])
                            cand_list.append({
                                "plate": clean_plate,
                                "conf": float(ocr_conf),
                                "blur": float(blur_score),
                                "frame": frame,
                                "crop": enhanced_plate_photo,
                                "box": full_box,
                                "time": now
                            })
                            # Keep observations fresh within 3.0s window, max 10 frames
                            cand_list = [c for c in cand_list if (now - c["time"]) <= 3.0][-10:]
                            self.track_candidates[track_key] = cand_list

                        # 3. Configurable Multi-Frame Consensus Voting
                        req_consensus = max(1, int(self.config.get("consensus_required_frames", 1)))
                        num_readings = len(cand_list)
                        if num_readings < req_consensus:
                            # Wait until minimum required frames are gathered
                            continue

                        plate_scores = {}
                        for item in cand_list:
                            p = item["plate"]
                            c = item["conf"]
                            plate_scores[p] = plate_scores.get(p, 0.0) + c

                        max_score = max(plate_scores.values())
                        tied_candidates = [p for p, sc in plate_scores.items() if abs(sc - max_score) < 1e-4]

                        if len(tied_candidates) == 1:
                            voted_plate = tied_candidates[0]
                        else:
                            # Character-level vote across readings of the same length for tie-breaking
                            target_len = len(tied_candidates[0])
                            same_len_readings = [item for item in cand_list if len(item["plate"]) == target_len]
                            if same_len_readings:
                                char_voted = []
                                for ch_idx in range(target_len):
                                    char_scores = {}
                                    for item in same_len_readings:
                                        ch = item["plate"][ch_idx]
                                        char_scores[ch] = char_scores.get(ch, 0.0) + item["conf"]
                                    best_char = max(char_scores.keys(), key=lambda k: char_scores[k])
                                    char_voted.append(best_char)
                                voted_plate = "".join(char_voted)
                                if voted_plate not in tied_candidates:
                                    voted_plate = max(tied_candidates, key=lambda p: max(item["conf"] for item in cand_list if item["plate"] == p))
                            else:
                                voted_plate = tied_candidates[0]

                        agreeing_readings = [item for item in cand_list if item["plate"] == voted_plate]
                        agreeing_count = len(agreeing_readings)

                        # Enforce consensus: Must meet required agreeing frames!
                        # Never accept an un-agreed plate just because readings accumulated.
                        if agreeing_count < req_consensus:
                            if num_readings >= 10:
                                with self.data_lock:
                                    self.track_candidates[track_key] = cand_list[-3:]
                            continue

                        # Average confidence of the readings that agreed
                        verified_conf = sum(item["conf"] for item in agreeing_readings) / float(agreeing_count)

                        # Select sharpest crop among agreeing readings for visual evidence
                        best_obs = max(agreeing_readings, key=lambda c: (c["conf"] * 0.4 + (min(c["blur"], 300.0) / 300.0) * 0.6))

                        final_plate = voted_plate
                        verified_full = best_obs["frame"].copy()
                        verified_plate = best_obs["crop"].copy()
                        verified_box = best_obs["box"]

                        with self.data_lock:
                            if track_key in self.track_candidates:
                                del self.track_candidates[track_key]
                            last_plate = self.last_detected_plates.get(cam_id, "")
                            last_time = self.last_detection_times.get(cam_id, 0)

                        is_same = (final_plate == last_plate)
                        req_cooldown = self.same_plate_cooldown if is_same else self.cooldown_seconds
                        if (now - last_time) < req_cooldown:
                            continue

                        elapsed_ms = (now - t_start) * 1000.0

                        # Generate Auto-Distance Adjusted, HD Super-Resolution Zoomed & Enhanced Evidence Snap
                        target_snap_w = int(self.config.get("snapshot_target_width", 720))
                        auto_zoomed_enhanced_plate = self._create_auto_zoomed_enhanced_plate_snap(
                            frame=verified_full,
                            plate_box=verified_box,
                            target_width=target_snap_w
                        )
                        snap2_h, snap2_w = auto_zoomed_enhanced_plate.shape[:2]
                        blur_val = float(best_obs.get("blur", 0.0))

                        print(f"[ANPR] ══════════════════════════════════════════")
                        print(f"[ANPR] ⚡ LANE {cam_id} CONSENSUS VERIFIED IN {elapsed_ms:.0f}ms! (Track: {track_id}, Frames: {agreeing_count})")
                        print(f"[ANPR] 📸 SNAP 1: Full Vehicle ({w_full}x{h_full})")
                        print(f"[ANPR] 📸 SNAP 2: Auto-Zoomed HD Plate ({snap2_w}x{snap2_h}, Blur: {blur_val:.1f})")
                        print(f"[ANPR]    → Plate: {final_plate} [{verified_conf*100:.0f}%] | Camera: {cam_name}")
                        print(f"[ANPR] ══════════════════════════════════════════")

                        frozen_snap = self._prepare_frozen_snapshot_frame(
                            frame=verified_full,
                            box=verified_box,
                            plate_text=final_plate,
                            cam_name=cam_name,
                            cam_ip=cam_ip,
                            enhanced_plate=auto_zoomed_enhanced_plate
                        )

                        with self.data_lock:
                            self.frozen_snapshots[cam_id] = frozen_snap
                            self.camera_modes[cam_id] = "HOLD_SNAPSHOT"
                            self.last_detected_plates[cam_id] = final_plate
                            self.last_detection_times[cam_id] = now
                            if track_id > 0:
                                self.verified_tracks.add((cam_id, track_id))
                                if len(self.verified_tracks) > 500:
                                    self.verified_tracks.clear()

                        hold_ms = int(self.snapshot_hold_seconds * 1000)
                        self.after(0, lambda cid=cam_id, hms=hold_ms: self._schedule_unfreeze(cid, hms))

                        safe_cam = re.sub(r'[^A-Za-z0-9_-]', '_', str(cam_name))
                        safe_plate = re.sub(r'[^A-Za-z0-9_-]', '_', str(final_plate))
                        ts = datetime.now().strftime('%Y%m%d_%H%M%S')
                        snap1_filename = f"SNAP1_VEHICLE_{safe_cam}_{safe_plate}_{ts}.jpg"
                        snap2_filename = f"SNAP2_PLATE_{safe_cam}_{safe_plate}_{ts}.jpg"
                        photo_url = f"/snapshots/{snap1_filename}"

                        # Save snapshots to disk asynchronously
                        threading.Thread(
                            target=self._save_snapshots_async,
                            args=(frozen_snap, auto_zoomed_enhanced_plate, snap1_filename, snap2_filename),
                            daemon=True
                        ).start()

                        # Dispatch verification event with the real-time snapshot photo_url
                        threading.Thread(
                            target=self._process_verified_plate_async,
                            args=(final_plate, cam_id, cam_name, cam_ip, direction, verified_conf, cam_info, photo_url),
                            daemon=True
                        ).start()

                        break

            except Exception as ex:
                print(f"[ANPR Lane {cam_id}] Error: {ex}")

            time.sleep(0.02)

    def _save_snapshots_async(self, snap1, snap2, snap1_filename, snap2_filename):
        """Asynchronously writes high-resolution vehicle and plate snaps to disk with sanitized paths across all target locations."""
        target_dirs = {self.snapshots_dir}
        src_snap_dir = os.path.join(CURRENT_DIR, "snapshots")
        dist_snap_dir = os.path.join(CURRENT_DIR, "dist", "GateCameraClient", "snapshots")
        if os.path.exists(src_snap_dir):
            target_dirs.add(src_snap_dir)
        if os.path.exists(dist_snap_dir):
            target_dirs.add(dist_snap_dir)

        for d in target_dirs:
            try:
                os.makedirs(d, exist_ok=True)
                cv2.imwrite(os.path.join(d, snap1_filename), snap1, [cv2.IMWRITE_JPEG_QUALITY, 96])
                cv2.imwrite(os.path.join(d, snap2_filename), snap2, [cv2.IMWRITE_JPEG_QUALITY, 96])
            except Exception as snap_err:
                print(f"[Snapshot Save] Warning writing to {d}: {snap_err}")
        print(f"[ANPR] 💾 Saved HD Evidence: {snap1_filename} & {snap2_filename} (Auto-Zoom Enhanced)")

    def _schedule_unfreeze(self, cam_id, hold_ms):
        """Cancels any prior unfreeze timer and guarantees quadrant switches back to live stream."""
        existing_timer = self.resume_timers.get(cam_id)
        if existing_timer is not None:
            try:
                self.after_cancel(existing_timer)
            except Exception:
                pass
        self.resume_timers[cam_id] = self.after(hold_ms, lambda: self._resume_live_stream(cam_id))

    def _resume_live_stream(self, cam_id):
        """Thread-safely switches camera quadrant back to live video feed after snapshot hold."""
        with self.data_lock:
            self.camera_modes[cam_id] = "LIVE"
            self.frozen_snapshots.pop(cam_id, None)
        self.resume_timers.pop(cam_id, None)
        print(f"[ANPR] 🎥 Camera {cam_id}: Resumed LIVE stream feed.")

    def _process_verified_plate_async(self, plate, cam_id, cam_name, cam_ip, direction, conf, cam_info, photo_url=None):
        try:
            ok, decision, reason, trigger_barrier, result_data = self.backend.send_anpr_event(
                plate_number=plate,
                camera_ip=cam_ip,
                direction=direction,
                confidence=conf,
                plate_image_url=photo_url
            )

            is_auth = "auth" in decision.lower()
            if trigger_barrier or is_auth:
                print(f"[ANPR Lane {cam_id}] Plate {plate} Authorized! VMS Server is triggering the merged Boom Barrier Controller.")
            else:
                print(f"[ANPR Lane {cam_id}] Plate {plate} {decision}: {reason}")

            self.after(0, lambda: self._update_ui_on_plate_verified(plate, cam_id, cam_name, decision, reason, is_auth, result_data, conf))
        except Exception as ex:
            print(f"[ANPR Lane {cam_id}] Backend communication warning: {ex}")
            self.after(0, lambda: self._update_ui_on_plate_verified(plate, cam_id, cam_name, "Local Verified", "Offline Mode", False, {}, conf))

    def _update_ui_on_plate_verified(self, plate, cam_id, cam_name, decision, reason, is_auth, result_data, conf):
        tile_idx = cam_id - 1
        if 0 <= tile_idx < len(self.tiles):
            tile = self.tiles[tile_idx]

            formatted_plate = plate
            m = re.match(r'^([A-Z]{2})([0-9]{1,2})([A-Z]{0,3})([0-9]{4})$', plate)
            if m:
                mid = f" {m.group(3)}" if m.group(3) else ""
                formatted_plate = f"{m.group(1)} {m.group(2)}{mid} {m.group(4)}"

            # Fixed border_width (never changes size!)
            if is_auth:
                tile["plate_box"].configure(border_color="#10b981", fg_color="#ecfdf5")
                tile["lbl_plate_number"].configure(text=formatted_plate, text_color="#065f46")
                tile["lbl_decision"].configure(
                    text="✓ AUTHORIZED • OPENED",
                    fg_color="#dcfce7",
                    text_color="#15803d"
                )
                tile["card"].configure(border_color="#10b981")
            else:
                tile["plate_box"].configure(border_color="#ef4444", fg_color="#fef2f2")
                tile["lbl_plate_number"].configure(text=formatted_plate, text_color="#991b1b")
                tile["lbl_decision"].configure(
                    text="✗ UNREGISTERED • DENIED",
                    fg_color="#fee2e2",
                    text_color="#b91c1c"
                )
                tile["card"].configure(border_color="#ef4444")

            owner_name = result_data.get("ownerName") or result_data.get("OwnerName") or "Unlisted Vehicle"
            owner_org = result_data.get("ownerOrganisation") or result_data.get("OwnerOrganisation") or ""
            gate_name = result_data.get("gateName") or result_data.get("GateName") or cam_name

            org_str = f" ({owner_org})" if owner_org else ""
            details_text = f"Owner: {owner_name}{org_str} • Gate: {gate_name} • Reason: {reason or 'Evaluated'}"
            tile["lbl_details"].configure(text=details_text)

            now_str = datetime.now().strftime("%I:%M:%S %p")
            tile["lbl_time"].configure(text=f"{now_str} • Conf: {conf*100:.0f}%")

            # Reset card border color after 4 seconds
            self.after(4000, lambda: tile["card"].configure(border_color="#cbd5e1"))

    def update_clock(self):
        now_str = datetime.now().strftime("%Y-%m-%d  •  %I:%M:%S %p")
        self.lbl_clock.configure(text=now_str)
        self.after(1000, self.update_clock)

    def on_closing(self):
        self.anpr_running = False
        for timer_id in list(self.resume_timers.values()):
            try:
                self.after_cancel(timer_id)
            except Exception:
                pass
        self.resume_timers.clear()
        for stream in self.camera_streams:
            try:
                stream.stop()
            except Exception:
                pass
        try:
            self.quit()
        except Exception:
            pass
        self.destroy()

if __name__ == "__main__":
    app = GateCameraClientApp()
    app.mainloop()
