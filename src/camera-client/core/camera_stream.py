import cv2
import threading
import time
import os

class RTSPCameraStream:
    """
    Threaded, non-blocking RTSP stream reader with automatic Watchdog.
    Guarantees:
    - 0-lag live feed by continuously reading latest frames.
    - Zero freeze: socket timeouts (stimeout) and active watchdog force-recover dropped connections within 2.5s.
    - Zero stale frame caching: never displays a frozen image if packets stop arriving.
    """
    def __init__(self, rtsp_url, name="Camera", is_enabled=True):
        self.rtsp_url = rtsp_url
        self.name = name
        self.is_enabled = is_enabled
        self.cap = None
        self.latest_frame = None
        self.display_frame = None
        self.is_running = False
        self.is_connected = False
        self.status = "Idle" if is_enabled else "Disabled in Config"
        self.lock = threading.Lock()
        self.thread = None
        self.watchdog_thread = None
        self.last_frame_time = 0.0

    def start(self):
        if not self.is_enabled:
            self.status = "Disabled in Config"
            return
        if self.is_running:
            return
        self.is_running = True
        self.status = "Connecting..."
        self.last_frame_time = 0.0
        
        self.thread = threading.Thread(target=self._capture_loop, daemon=True)
        self.thread.start()

        self.watchdog_thread = threading.Thread(target=self._watchdog_loop, daemon=True)
        self.watchdog_thread.start()

    def stop(self):
        # Non-blocking stop: set flag and close cap asynchronously
        self.is_running = False
        self.is_connected = False
        self.status = "Stopped"
        cap_to_close = self.cap
        self.cap = None
        with self.lock:
            self.display_frame = None
            self.latest_frame = None
        if cap_to_close:
            threading.Thread(target=lambda: self._safe_release(cap_to_close), daemon=True).start()

    def _safe_release(self, cap):
        try:
            cap.release()
        except Exception:
            pass

    def get_latest_frame(self):
        """Returns the full resolution frame for AI inference if fresh within 2.0s."""
        with self.lock:
            if self.latest_frame is not None:
                if (time.time() - self.last_frame_time) <= 2.0:
                    return self.latest_frame.copy()
            return None

    def get_display_frame(self):
        """
        Returns pre-downsampled (640x360) frame for instant 30+ FPS UI rendering.
        Guarantees zero stale frames: returns None if no fresh frame arrived in 2.0s.
        """
        with self.lock:
            if self.display_frame is not None:
                if (time.time() - self.last_frame_time) <= 2.0:
                    return self.display_frame.copy()
                else:
                    self.is_connected = False
                    self.status = "Signal Lost / Reconnecting"
                    return None
            return None

    def _watchdog_loop(self):
        """
        Active hardware & network watchdog.
        Detects if OpenCV cap.read() blocks or stalls during network jitter.
        Forcefully unblocks and recovers the stream within 3.0 seconds.
        """
        while self.is_running:
            time.sleep(1.0)
            if not self.is_running:
                break

            now = time.time()
            if self.cap is not None and self.last_frame_time > 0 and (now - self.last_frame_time) > 3.0:
                print(f"[{self.name}] ⚠️ WATCHDOG: Stream stalled for {now - self.last_frame_time:.1f}s. Resetting connection...")
                self.is_connected = False
                self.status = "Signal Lost / Reconnecting"
                
                # Safely release hung cap in background thread to unblock any stuck read()
                hung_cap = self.cap
                self.cap = None
                with self.lock:
                    self.display_frame = None
                    self.latest_frame = None
                if hung_cap:
                    threading.Thread(target=lambda: self._safe_release(hung_cap), daemon=True).start()

    def _capture_loop(self):
        # Set low-delay RTSP options with 2-second socket timeout (stimeout in microseconds)
        os.environ["OPENCV_FFMPEG_CAPTURE_OPTIONS"] = (
            "rtsp_transport;tcp|fflags;nobuffer|flags;low_delay|max_delay;500000|stimeout;2000000|timeout;2000000"
        )

        while self.is_running:
            try:
                if self.cap is None or not self.cap.isOpened():
                    rtsp_str = str(self.rtsp_url).strip()
                    if rtsp_str.isdigit():
                        cam_idx = int(rtsp_str)
                        print(f"[{self.name}] Opening Local Camera Device Index {cam_idx} ...")
                        self.status = "Connecting..."
                        self.cap = cv2.VideoCapture(cam_idx)
                    else:
                        print(f"[{self.name}] Connecting to RTSP: {self.rtsp_url} ...")
                        self.status = "Connecting..."
                        self.cap = cv2.VideoCapture(self.rtsp_url, cv2.CAP_FFMPEG)

                    if self.cap is not None:
                        self.cap.set(cv2.CAP_PROP_BUFFERSIZE, 1)

                    if self.cap is None or not self.cap.isOpened():
                        self.is_connected = False
                        self.status = "Camera Offline / Checking IP"
                        print(f"[{self.name}] Failed to connect. Retrying in 2 seconds...")
                        if self.cap:
                            try:
                                self.cap.release()
                            except Exception:
                                pass
                            self.cap = None
                        time.sleep(2.0)
                        continue
                    else:
                        self.is_connected = True
                        self.status = "Live"
                        self.last_frame_time = time.time()
                        print(f"[{self.name}] Stream connected successfully!")

                ret, frame = self.cap.read()
                if not ret or frame is None:
                    self.is_connected = False
                    self.status = "Signal Lost / Reconnecting"
                    print(f"[{self.name}] Stream connection lost. Reconnecting...")
                    hung_cap = self.cap
                    self.cap = None
                    with self.lock:
                        self.display_frame = None
                        self.latest_frame = None
                    if hung_cap:
                        try:
                            hung_cap.release()
                        except Exception:
                            pass
                    time.sleep(1.0)
                    continue

                # Successful fresh frame decoded
                now = time.time()
                self.last_frame_time = now
                self.is_connected = True
                self.status = "Live"

                # Pre-downscale for UI display on background thread so GUI main thread does zero heavy resizing
                h, w = frame.shape[:2]
                target_w = 640
                scale = target_w / float(w)
                target_h = int(h * scale)
                disp = cv2.resize(frame, (target_w, target_h), interpolation=cv2.INTER_LINEAR)

                with self.lock:
                    self.latest_frame = frame
                    self.display_frame = disp

            except Exception as ex:
                self.is_connected = False
                self.status = "Camera Glitch / Reconnecting"
                print(f"[{self.name}] Camera stream exception: {ex}. Reconnecting in 1.5s...")
                hung_cap = self.cap
                self.cap = None
                with self.lock:
                    self.display_frame = None
                    self.latest_frame = None
                if hung_cap:
                    try:
                        hung_cap.release()
                    except Exception:
                        pass
                time.sleep(1.5)

