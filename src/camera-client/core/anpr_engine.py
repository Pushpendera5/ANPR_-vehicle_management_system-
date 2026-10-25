import re
import cv2
import numpy as np
import torch
import os
import csv
from datetime import datetime

try:
    threads = min(8, os.cpu_count() or 4)
    torch.set_num_threads(threads)
except Exception:
    pass

from ultralytics import YOLO

try:
    from core.lprnet_engine import IndianLPRNetEngine
except ImportError:
    try:
        from lprnet_engine import IndianLPRNetEngine
    except ImportError:
        IndianLPRNetEngine = None


class IndianAnprEngine:
    """
    High-Performance Indian ANPR Engine
    - Detector: YOLOv8 trained on Indian plates (prioritizes ONNX Runtime)
    - Reader: Custom LPRNet trained on 10M real Indian plates (pure LPRNet, zero EasyOCR)
    - MoRTH Plate Normalization & 2-Line Plate Handling
    """

    def __init__(self, model_path=None):
        base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

        # Priority order for YOLO Plate Detector:
        # 1. User-supplied model_path (if exists)
        # 2. models/license_plate_detector.onnx (Ultra-Fast ONNX Runtime)
        # 3. models/license_plate_detector.pt (PyTorch weights)
        # 4. models/plate_detector_best.pt
        # 5. checkpoints/license_plate_detector.onnx
        # 6. checkpoints/plate_detector_best.pt
        resolved_path = None
        if model_path:
            p = model_path if os.path.isabs(model_path) else os.path.join(base_dir, model_path)
            if os.path.exists(p):
                resolved_path = p

        if not resolved_path:
            candidates = [
                os.path.join(base_dir, "models", "license_plate_detector.onnx"),
                os.path.join(base_dir, "models", "license_plate_detector.pt"),
                os.path.join(base_dir, "models", "plate_detector_best.pt"),
                os.path.join(base_dir, "checkpoints", "license_plate_detector.onnx"),
                os.path.join(base_dir, "checkpoints", "plate_detector_best.pt"),
            ]
            for cand in candidates:
                if os.path.exists(cand):
                    resolved_path = cand
                    break

        if not resolved_path or not os.path.exists(resolved_path):
            raise RuntimeError(f"[ANPR] Fatal: YOLO license plate detector weights not found! Checked: {candidates}")

        print(f"[ANPR] Loading YOLOv8 License Plate Detector from {resolved_path}...")
        self.model = YOLO(resolved_path, task='detect')
        print(f"[ANPR] Loaded YOLO License Plate Detector: {resolved_path}")

        # STEP 1 & 2: Pure LPRNet Neural Recognition Engine (EasyOCR completely removed)
        if IndianLPRNetEngine is None:
            raise RuntimeError("[ANPR] Fatal: Could not import IndianLPRNetEngine! LPRNet is required as the primary recognition engine.")

        print("[ANPR] Initializing 10M-Trained Indian LPRNet Neural Engine...")
        self.lprnet = IndianLPRNetEngine()
        if not getattr(self.lprnet, 'is_loaded', False):
            raise RuntimeError("[ANPR] Fatal: LPRNet Engine failed to load! Never silently falling back.")

        print(f"[ANPR] Loaded LPRNet Engine: {self.lprnet.model_path}")
        print("[ANPR] Engine Ready with Pure LPRNet Neural Recognition Pipeline!")

        # STEP 4: Setup OCR Audit Logging and Crop Saving
        self.logs_dir = os.path.join(base_dir, "logs")
        self.crops_dir = os.path.join(self.logs_dir, "crops")
        os.makedirs(self.crops_dir, exist_ok=True)
        self.ocr_log_path = os.path.join(self.logs_dir, "ocr_log.csv")
        self._init_ocr_log()

    def _init_ocr_log(self):
        """Initializes the OCR log CSV file with standard headers if it does not exist."""
        if not os.path.exists(self.ocr_log_path):
            try:
                with open(self.ocr_log_path, mode='w', newline='', encoding='utf-8') as f:
                    writer = csv.writer(f)
                    writer.writerow(["timestamp", "camera", "track_id", "raw_text", "normalized_text", "confidence", "crop_path"])
            except Exception as e:
                print(f"[ANPR] Warning initializing OCR log: {e}")

    def _log_ocr_read(self, camera, track_id, raw_text, norm_text, conf, crop):
        """Appends every plate read to logs/ocr_log.csv and saves crop image to logs/crops/."""
        try:
            now = datetime.now()
            ts_str = now.strftime("%Y-%m-%d %H:%M:%S")
            ts_fn = now.strftime("%Y%m%d_%H%M%S_%f")
            crop_fn = f"crop_{ts_fn}_track{track_id}.jpg"
            crop_path = os.path.join(self.crops_dir, crop_fn)
            if crop is not None and crop.size > 0:
                cv2.imwrite(crop_path, crop, [cv2.IMWRITE_JPEG_QUALITY, 95])
            else:
                crop_path = ""

            with open(self.ocr_log_path, mode='a', newline='', encoding='utf-8') as f:
                writer = csv.writer(f)
                writer.writerow([ts_str, camera, track_id, raw_text, norm_text or "", f"{conf:.4f}", crop_path])
        except Exception:
            pass

    # STEP 5: Positional Character Mapping Tables
    VALID_STATE_CODES = {
        'AN', 'AP', 'AR', 'AS', 'BR', 'CG', 'CH', 'DD', 'DN', 'DL',
        'GA', 'GJ', 'HP', 'HR', 'JH', 'JK', 'KA', 'KL', 'LA', 'LD',
        'MH', 'ML', 'MN', 'MP', 'MZ', 'NL', 'OD', 'PB', 'PY',
        'RJ', 'SK', 'TN', 'TR', 'TS', 'UK', 'UP', 'WB'
    }

    # Obvious state prefix confusions only (no aggressive rules)
    STATE_FIXES = {
        '0L': 'DL', 'OL': 'DL', 'BL': 'DL',
        'M8': 'MH',
        'H8': 'HR',
        'U8': 'UP', 'U9': 'UP',
        'B8': 'BR',
        'W8': 'WB'
    }

    # Simple positional fixes for digit positions
    DIGIT_FIXES = {
        'O': '0', 'D': '0',
        'I': '1',
        'B': '8',
        'S': '5',
        'Z': '2',
        'G': '6'
    }

    # Simple positional fixes for letter positions
    LETTER_FIXES = {
        '0': 'O',
        '1': 'I',
        '8': 'B',
        '5': 'S',
        '2': 'Z',
        '6': 'G'
    }

    @classmethod
    def normalize_indian_plate(cls, raw_text):
        """
        STEP 5: Generic MoRTH-Compliant Positional Normalizer for Indian License Plates.
        - Preserves already-valid plates without modification.
        - Fixes positional digit/letter confusions (O/0, I/1, B/8, S/5, Z/2, G/6).
        - Strips prefix watermarks and phantom trailing border strokes only when invalid.
        - Supports Delhi 1-digit RTO (DL 9 CAY 3140), 2-digit RTOs, other states, and BH series.
        """
        if not raw_text:
            return None

        clean = re.sub(r'[^A-Z0-9]', '', str(raw_text).strip().upper())
        if len(clean) < 7:
            return None

        # Filter out timestamps / camera clocks
        if re.search(r'202[3-9][01][0-9][0-3][0-9]', clean):
            return None

        # 1. Check Bharat (BH) series first (e.g. 22BH1234AA)
        bh_match = re.search(r'([0-9]{2}BH[0-9]{4}[A-Z]{1,2})', clean)
        if bh_match:
            return bh_match.group(1)

        # 2. Strip prefix watermarks (IND, INDIA)
        for pfx in ["INDIA", "INDF", "INDI", "IND"]:
            if clean.startswith(pfx) and len(clean) >= 10:
                clean = clean[len(pfx):]
                break

        # 2b. If string does not start with a valid state, check if a valid state starts at offset 1 or 2
        # (Generic removal of 1-2 character IND logo/border noise before state code)
        if clean[:2] not in cls.VALID_STATE_CODES and clean[:2] not in cls.STATE_FIXES:
            for offset in (1, 2):
                if len(clean) - offset >= 7:
                    cand_st = clean[offset:offset+2]
                    if cand_st in cls.VALID_STATE_CODES or cand_st in cls.STATE_FIXES:
                        rem = clean[offset:]
                        if 7 <= len(rem) <= 10:
                            clean = rem
                            break

        # 3. If string is ALREADY a valid Indian plate, return it UNCHANGED!
        m_valid = re.match(r'^([A-Z]{2})([0-9]{1,2})([A-Z]{0,3})([0-9]{4})$', clean)
        if m_valid and m_valid.group(1) in cls.VALID_STATE_CODES:
            st = m_valid.group(1)
            rto = m_valid.group(2)
            # RTO '0' is invalid; non-DL states strictly require 2-digit RTO (01-99)
            if rto != '0' and (len(rto) == 2 or st == 'DL'):
                return clean

        # 4. Strip phantom trailing right-border frame artifact ONLY if not already matching a valid plate
        if len(clean) >= 10 and clean[-1] in ('I', '1', 'L', 'T', 'J'):
            candidate_4 = clean[-5:-1]
            if candidate_4.isdigit():
                if not m_valid:
                    clean = clean[:-1]

        # 5. Resolve State Code (first 2 characters)
        st = clean[:2]
        if st in cls.VALID_STATE_CODES:
            state_code = st
        elif st in cls.STATE_FIXES:
            state_code = cls.STATE_FIXES[st]
        else:
            c0 = cls.LETTER_FIXES.get(st[0], st[0])
            c1 = cls.LETTER_FIXES.get(st[1], st[1])
            cand_st = c0 + c1
            if cand_st in cls.VALID_STATE_CODES:
                state_code = cand_st
            elif cand_st in cls.STATE_FIXES:
                state_code = cls.STATE_FIXES[cand_st]
            else:
                return None

        # 6. Resolve Last 4 Digits (strictly numeric)
        last4_raw = clean[-4:]
        last4_list = []
        for c in last4_raw:
            if c.isdigit():
                last4_list.append(c)
            elif c in cls.DIGIT_FIXES:
                last4_list.append(cls.DIGIT_FIXES[c])
            else:
                return None
        last4 = "".join(last4_list)

        # 7. Middle segment (between 2-letter state code and 4-digit number)
        middle = clean[2:-4]
        if not middle:
            return None

        # Option 1: 1-digit RTO (Delhi DL only: e.g. DL 9 CAY 3140, DL 1 C 1234)
        cand1 = None
        rto1_raw = middle[0]
        rto1 = cls.DIGIT_FIXES.get(rto1_raw, rto1_raw) if not rto1_raw.isdigit() else rto1_raw
        if rto1.isdigit() and rto1 != '0':
            raw_series1 = middle[1:]
            s1_chars = []
            valid_s1 = True
            for c in raw_series1:
                if c.isalpha():
                    s1_chars.append(c)
                elif c in cls.LETTER_FIXES:
                    s1_chars.append(cls.LETTER_FIXES[c])
                else:
                    valid_s1 = False
                    break
            if valid_s1 and len(s1_chars) <= 3:
                cand1 = f"{state_code}{rto1}{''.join(s1_chars)}{last4}"

        # Option 2: 2-digit RTO (All states: e.g. MH 12 DE 1431, DL 09 CA 3140)
        cand2 = None
        if len(middle) >= 2:
            rto2_0 = cls.DIGIT_FIXES.get(middle[0], middle[0]) if not middle[0].isdigit() else middle[0]
            rto2_1 = cls.DIGIT_FIXES.get(middle[1], middle[1]) if not middle[1].isdigit() else middle[1]
            if rto2_0.isdigit() and rto2_1.isdigit():
                rto2 = rto2_0 + rto2_1
                raw_series2 = middle[2:]
                s2_chars = []
                valid_s2 = True
                for c in raw_series2:
                    if c.isalpha():
                        s2_chars.append(c)
                    elif c in cls.LETTER_FIXES:
                        s2_chars.append(cls.LETTER_FIXES[c])
                    else:
                        valid_s2 = False
                        break
                if valid_s2 and len(s2_chars) <= 3:
                    cand2 = f"{state_code}{rto2}{''.join(s2_chars)}{last4}"

        # Disambiguate between cand1 and cand2:
        if state_code != 'DL':
            selected = cand2 if cand2 else cand1
        else:
            # In Delhi, RTOs are 1-14.
            if cand1 and not cand2:
                selected = cand1
            elif cand2 and not cand1:
                selected = cand2
            elif cand1 and cand2:
                if cand2[2] == '0' and 1 <= int(cand2[2:4]) <= 14:
                    selected = cand2
                elif int(cand2[2:4]) > 14:
                    selected = cand1
                elif len(middle) == 4 and cand1[3].isalpha():
                    selected = cand1
                else:
                    selected = cand2
            else:
                selected = None

        if selected and re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4}$', selected):
            return selected

        return None

    def extract_plate_number(self, crop, camera_name="CAM", track_id=0):
        """
        STEP 4, 6, 8: Streamlined Pure LPRNet Plate Extraction Engine.
        - Checks 2-line plates (aspect ratio < 2.5): splits top/bottom halves and horizontally concatenates.
        - Runs LPRNet on crop.
        - If plate is wide enough, runs on crop with 10% left IND strip cut off.
        - Keeps the higher-confidence result.
        - Normalizes with fixed normalize_indian_plate().
        - Validates format: returns (plate, real_confidence) if valid, else (None, conf).
        - Logs every read to logs/ocr_log.csv and saves crop to logs/crops/.
        """
        if crop is None or not hasattr(crop, 'shape') or crop.size == 0 or crop.shape[0] < 5 or crop.shape[1] < 10:
            return None, 0.0

        h, w = crop.shape[:2]
        if h > w:
            crop = cv2.rotate(crop, cv2.ROTATE_90_CLOCKWISE)
            h, w = crop.shape[:2]

        all_views = []

        # 1. 2-Line Plates Handling (aspect ratio < 2.5)
        aspect = float(w) / float(h)
        if aspect < 2.5 and h >= 20 and w >= 20:
            mid_y = h // 2
            overlap = max(1, int(h * 0.10))
            top_half = crop[0 : min(h, mid_y + overlap), :]
            bot_half = crop[max(0, mid_y - overlap) : h, :]
            target_h = max(top_half.shape[0], bot_half.shape[0])
            top_res = cv2.resize(top_half, (int(top_half.shape[1] * target_h / top_half.shape[0]), target_h), interpolation=cv2.INTER_AREA)
            bot_res = cv2.resize(bot_half, (int(bot_half.shape[1] * target_h / bot_half.shape[0]), target_h), interpolation=cv2.INTER_AREA)
            two_line_concat = np.hstack([top_res, bot_res])

            t2_text, t2_conf, _ = self.lprnet.predict(two_line_concat)
            all_views.append((t2_text, float(t2_conf), "two_line"))

        # 2. Primary single-line LPRNet inference
        raw_text1, conf1, _ = self.lprnet.predict(crop)
        all_views.append((raw_text1, float(conf1), "full_crop"))

        # 3. Multi-margin left IND strip & border cuts (for HSRP plates)
        if w > 50:
            # 8% left cut (slight IND strip)
            cut8_x = max(1, int(w * 0.08))
            t_cut8, conf_cut8, _ = self.lprnet.predict(crop[:, cut8_x:])
            all_views.append((t_cut8, float(conf_cut8), "ind_cut_8"))

            # 12% left cut (full HSRP IND strip)
            cut12_x = max(2, int(w * 0.12))
            t_cut12, conf_cut12, _ = self.lprnet.predict(crop[:, cut12_x:])
            all_views.append((t_cut12, float(conf_cut12), "ind_cut_12"))

            # 10% left cut + 2% right border trim (on wide plates)
            if (w / float(h)) >= 2.2:
                cut10_x = max(2, int(w * 0.10))
                r_trim = max(1, int(w * 0.02))
                t_trim, conf_trim, _ = self.lprnet.predict(crop[:, cut10_x : w - r_trim])
                all_views.append((t_trim, float(conf_trim), "ind_and_border_cut"))

        # Evaluate and validate each view's transcription
        valid_candidates = []
        for raw_text, conf, view_name in all_views:
            if not raw_text:
                continue
            norm = self.normalize_indian_plate(raw_text)
            if not norm:
                continue
            
            # Strict verification of complete Indian plate format
            is_std = bool(re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4}$', norm))
            is_bh = bool(re.match(r'^[0-9]{2}BH[0-9]{4}[A-Z]{1,2}$', norm))
            if is_std:
                m_std = re.match(r'^([A-Z]{2})([0-9]{1,2})([A-Z]{0,3})([0-9]{4})$', norm)
                if m_std:
                    st, rto = m_std.group(1), m_std.group(2)
                    if rto != '0' and (len(rto) == 2 or st == 'DL'):
                        valid_candidates.append({
                            "norm": norm,
                            "conf": conf,
                            "raw": raw_text,
                            "view": view_name
                        })
            elif is_bh:
                valid_candidates.append({
                    "norm": norm,
                    "conf": conf,
                    "raw": raw_text,
                    "view": view_name
                })

        if valid_candidates:
            # Candidate selection: only complete validated plates can compete.
            # Pick highest confidence; on equal confidence pick the longer complete plate.
            best_cand = max(valid_candidates, key=lambda c: (c["conf"], len(c["norm"])))
            final_plate = best_cand["norm"]
            best_conf = best_cand["conf"]
            best_raw_text = best_cand["raw"]
        else:
            # No view produced a complete valid plate: return unreadable. Never promote partial reads.
            final_plate = None
            if all_views:
                best_view = max(all_views, key=lambda v: v[1])
                best_raw_text, best_conf, _ = best_view
            else:
                best_raw_text, best_conf = "", 0.0

        # Audit Logging
        self._log_ocr_read(
            camera=camera_name,
            track_id=track_id,
            raw_text=best_raw_text,
            norm_text=final_plate,
            conf=float(best_conf),
            crop=crop
        )

        return final_plate, float(best_conf)

    def track_plates(self, small_frame, det_conf=0.15):
        """
        STEP 7: Runs YOLOv8 with ByteTrack tracking.
        Maintains unique track_id across video frames.
        """
        detections = []
        h_frame, w_frame = small_frame.shape[:2]
        if det_conf is None or det_conf <= 0:
            det_conf = 0.15

        try:
            with torch.no_grad():
                results = self.model.track(
                    small_frame,
                    persist=True,
                    tracker="bytetrack.yaml",
                    verbose=False,
                    conf=det_conf
                )
        except Exception:
            try:
                with torch.no_grad():
                    results = self.model(small_frame, verbose=False, conf=det_conf)
            except Exception:
                results = []

        for r in results:
            if r.boxes is not None:
                for box in r.boxes:
                    b = box.xyxy[0].cpu().numpy().astype(int)
                    conf = float(box.conf[0])
                    x1, y1, x2, y2 = b

                    rel_y1 = float(y1) / float(h_frame)
                    rel_y2 = float(y2) / float(h_frame)
                    rel_x1 = float(x1) / float(w_frame)
                    if rel_y1 < 0.06:
                        continue
                    if rel_y1 < 0.12 and rel_x1 > 0.65:
                        continue
                    if rel_y2 > 0.98:
                        continue

                    bw = x2 - x1
                    bh = y2 - y1
                    track_id = int(box.id[0]) if (hasattr(box, 'id') and box.id is not None) else 0
                    if (bh > 6 and bw > 12) or (bw > 6 and bh > 12):
                        aspect = float(bw) / float(bh)
                        if (0.80 <= aspect <= 7.5) or (0.15 <= aspect <= 0.9):
                            detections.append({
                                "box_small": (x1, y1, x2, y2),
                                "conf": conf,
                                "track_id": track_id
                            })

        return detections

    def detect_plates(self, small_frame):
        """Standard detection alias."""
        return self.track_plates(small_frame)

    def read_plate_from_full_frame(self, full_frame, box_small, scale, camera_name="CAM", track_id=0):
        """
        Crops plate region from full resolution frame matching training padding (4%).
        Executes LPRNet recognition and returns (plate_text, confidence, box, crop).
        """
        h_full, w_full = full_frame.shape[:2]
        bx1, by1, bx2, by2 = box_small

        fx1 = int(bx1 / scale)
        fy1 = int(by1 / scale)
        fx2 = int(bx2 / scale)
        fy2 = int(by2 / scale)

        # STEP 3: Match training crop padding (4%)
        pad_x = max(int((fx2 - fx1) * 0.04), 4)
        pad_y = max(int((fy2 - fy1) * 0.04), 3)
        fx1_pad = max(0, fx1 - pad_x)
        fy1_pad = max(0, fy1 - pad_y)
        fx2_pad = min(w_full, fx2 + pad_x)
        fy2_pad = min(h_full, fy2 + pad_y)

        plate_crop = full_frame[fy1_pad:fy2_pad, fx1_pad:fx2_pad]
        if plate_crop.size == 0 or plate_crop.shape[0] < 10 or plate_crop.shape[1] < 20:
            return None, 0.0, (fx1, fy1, fx2, fy2), None

        plate_text, ocr_conf = self.extract_plate_number(plate_crop, camera_name=camera_name, track_id=track_id)
        return plate_text, ocr_conf, (fx1, fy1, fx2, fy2), plate_crop
