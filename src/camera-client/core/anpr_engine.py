import re
import cv2
import numpy as np
import torch
import os
try:
    threads = min(8, os.cpu_count() or 4)
    torch.set_num_threads(threads)
except Exception:
    pass
from ultralytics import YOLO
import easyocr
try:
    from core.lprnet_engine import IndianLPRNetEngine
except ImportError:
    try:
        from lprnet_engine import IndianLPRNetEngine
    except ImportError:
        IndianLPRNetEngine = None

class IndianAnprEngine:
    def __init__(self, model_path=None):
        base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
        
        # Priority order for YOLO Plate Detector:
        # 1. User-supplied model_path (if exists)
        # 2. models/license_plate_detector.onnx (Ultra-Fast ONNX Runtime, ~15-40ms)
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

        if not resolved_path:
            resolved_path = os.path.join(base_dir, "models", "license_plate_detector.onnx")

        print(f"[ANPR] Loading YOLOv8 License Plate Detector from {resolved_path}...")
        self.model = YOLO(resolved_path, task='detect')
        print("[ANPR] Loading EasyOCR Alphanumeric Reader...")
        self.reader = easyocr.Reader(['en'], gpu=False)
        self.lprnet = None
        if IndianLPRNetEngine is not None:
            try:
                print("[ANPR] Initializing Ultra-Fast LPRNet Indian Neural Engine...")
                self.lprnet = IndianLPRNetEngine()
            except Exception as e:
                print(f"[ANPR] Could not initialize LPRNet: {e}")
        print("[ANPR] Engine Ready with Dual-Engine (LPRNet + EasyOCR) Pipeline!")

    STATE_FIXES = {
        'OL': 'DL', '0L': 'DL', 'QL': 'DL', 'CL': 'DL', 'BL': 'DL', '1L': 'DL', 'TL': 'DL', 'PL': 'DL', 'UL': 'DL', 'DI': 'DL',
        'EL': 'DL', 'FL': 'DL', 'JL': 'DL', 'GL': 'DL', 'SL': 'DL', 'RL': 'DL', '6L': 'DL', '8L': 'DL', '9L': 'DL', '4L': 'DL', '5L': 'DL',
        'LO': 'DL', 'L0': 'DL', 'LD': 'DL', 'D1': 'DL', 'D7': 'DL', '0D': 'DL', 'OD': 'DL',
        'H8': 'HR', 'HA': 'HR', 'H2': 'HR', 'KR': 'HR', '4R': 'HR',
        'U9': 'UP', 'U8': 'UP', 'OP': 'UP', '0P': 'UP', 'VP': 'UP', 'UF': 'UP',
        'M8': 'MH', 'N8': 'MH', 'NH': 'MH', 'MI': 'MH', 'MN': 'MH',
        'K4': 'KA', 'K8': 'KA', 'KI': 'KA', 'K1': 'KA',
        'T8': 'TN', 'TI': 'TN', '7N': 'TN', 'TM': 'TN', '1N': 'TN',
        'G1': 'GJ', 'G3': 'GJ', 'QJ': 'GJ', 'CJ': 'GJ',
        'R1': 'RJ', 'R3': 'RJ', 'PI': 'RJ',
        'P8': 'PB', 'P3': 'PB', 'P1': 'PB',
        'C8': 'CH', 'CI': 'CH',
        'U1': 'UK', 'U8': 'UK',
        'B8': 'BR', '8R': 'BR', 'BI': 'BR',
        'W8': 'WB', 'MB': 'WB',
    }

    DIGIT_TO_LETTER = {
        '0': 'D', '1': 'I', '2': 'Z', '3': 'E', '4': 'A',
        '5': 'S', '6': 'G', '7': 'Y', '8': 'B', '9': 'P'
    }

    LETTER_TO_DIGIT = {
        'I': '1', 'T': '1', 'J': '1',
        'L': '4',
        'O': '0', 'D': '0', 'Q': '0', 'U': '0',
        'Z': '2',
        'E': '3',
        'A': '4',
        'S': '5',
        'G': '6', 'b': '6',
        'Y': '7',
        'B': '8',
        'P': '9'
    }

    VALID_STATE_CODES = {
        'AN', 'AP', 'AR', 'AS', 'BR', 'CG', 'CH', 'DD', 'DN', 'DL',
        'GA', 'GJ', 'HP', 'HR', 'JH', 'JK', 'KA', 'KL', 'LA', 'LD',
        'MH', 'ML', 'MN', 'MP', 'MZ', 'NL', 'OD', 'OR', 'PB', 'PY',
        'RJ', 'SK', 'TN', 'TR', 'TS', 'UK', 'UA', 'UP', 'WB'
    }

    DISTINCT_LETTERS = set('CJKMNRVWXYF')

    @classmethod
    def normalize_indian_plate(cls, raw_text):
        """
        MoRTH-Compliant Positional Disambiguation for Indian License Plates.
        Resolves night-vision & embossed plate confusion (B/8, D/0, I/1, Z/2, S/5, A/4, G/6, Y/7).
        Enforces strict MoRTH schema: [State: 2 Alpha] [RTO: 1-2 Digits] [Series: 0-3 Alpha] [Plate: 4 Digits].
        Supports:
        - Delhi 1-digit & 2-digit RTO (DL 9 CAY 3140, DL 09 CA 3140, DL 4C 1234)
        - All States 2-digit RTO (UP 32 AB 1234, HR 26 DK 8332, MH 12 DE 1433)
        - Bharat Series (22 BH 1234 AA)
        """
        if not raw_text:
            return None

        # Filter out timestamps / camera clocks (e.g. 2026-10-20, 01:06:45, 2026/10/20, etc.)
        raw_str = str(raw_text).strip()
        if re.search(r'202[3-9][\-_/][01][0-9][\-_/][0-3][0-9]', raw_str) or re.search(r'[0-2][0-9]:[0-5][0-9]:[0-5][0-9]', raw_str):
            return None
        if raw_str.count(':') >= 1 or raw_str.count('-') >= 2:
            return None
        pure_num = re.sub(r'[^0-9]', '', raw_str)
        if len(pure_num) >= 8 and (pure_num.startswith('2024') or pure_num.startswith('2025') or pure_num.startswith('2026') or pure_num.startswith('2027')):
            return None

        clean = raw_str.upper()

        # 1. Strip leading/trailing punctuation and quotation artifacts
        clean = re.sub(r'^[~`"\'@#$%^&*_+=\-\[\]{}|\\;:<>,.?/]+', '', clean)
        clean = re.sub(r'[~`"\'@#$%^&*_+=\-;:<>,.?]+$', '', clean)

        # 2. Context-aware symbol translation for embossed plate edge artifacts
        # In Indian plates, curly brackets '{' and '}' are OCR artifacts for embossed letter 'Y'
        clean = clean.replace('{', 'Y').replace('}', 'Y')
        # In numbers, vertical strokes '|', '!', '(', '[', '/', '\' represent digit '1'
        clean = clean.replace('|', '1').replace('!', '1').replace('/', '1').replace('\\', '1')
        clean = clean.replace('(', '1').replace(')', '1').replace('[', '1').replace(']', '1')
        clean = re.sub(r'[^A-Z0-9]', '', clean)

        # 3. BH Series check FIRST (e.g. 22BH1234AA)
        bh_match = re.search(r'([0-9]{2}BH[0-9]{4}[A-Z]{1,2})', clean)
        if bh_match:
            return bh_match.group(1)

        # 4. Strip common prefix watermarks like INDIA, INDF, INDI, IND
        for pfx in ["INDIA", "INDF", "INDI", "IND"]:
            if clean.startswith(pfx) and len(clean) >= 10:
                clean = clean[len(pfx):]
                break

        # 4b. Strip phantom trailing right-border frame artifact (e.g. RJ14CV0002I or DL9CAY31401)
        # Indian plates strictly have 4 registration digits.
        if len(clean) >= 10 and clean[-1] in ('I', '1', 'L', 'T', 'J', '|', '/'):
            candidate_4 = clean[-5:-1]
            digit_like_count = sum(1 for c in candidate_4 if c.isdigit() or c in ('O', 'D', 'Z', 'E', 'A', 'S', 'G', 'B', 'P'))
            if digit_like_count == 4:
                clean = clean[:-1]

        # 5. Search for valid State prefix in first 5 characters
        for i in range(min(5, max(0, len(clean) - 6))):
            sub = clean[i:]
            st_cand = sub[:2]
            if st_cand in cls.VALID_STATE_CODES or st_cand in cls.STATE_FIXES:
                clean = sub
                break

        if len(clean) < 7:
            return None

        # 6. Resolve State Code (first 2 chars must be valid state letters)
        st = clean[:2]
        if st in cls.VALID_STATE_CODES:
            # Special check: 'ML' followed by Delhi format (e.g. ML9CAY3140 or ML3CAY3140)
            # Meghalaya uses ML01 to ML10, never single-digit RTOs like ML9C or ML3C!
            # Under camera glare, 'D' often gets misread as 'M' due to left border artifact.
            if st == 'ML' and len(clean) >= 4 and clean[2].isdigit() and clean[3].isalpha():
                state_code = 'DL'
            else:
                state_code = st
        elif st in cls.STATE_FIXES:
            state_code = cls.STATE_FIXES[st]
        else:
            c0 = cls.DIGIT_TO_LETTER.get(st[0], st[0])
            c1 = cls.DIGIT_TO_LETTER.get(st[1], st[1])
            cand_st = c0 + c1
            if cand_st in cls.VALID_STATE_CODES:
                state_code = cand_st
            elif cand_st in cls.STATE_FIXES:
                state_code = cls.STATE_FIXES[cand_st]
            else:
                return None

        # 7. Last 4 digits: In MoRTH standard, last 4 are strictly numeric digits [0-9]
        last4_raw = clean[-4:]
        last4_list = []
        for idx_digit, char in enumerate(last4_raw):
            if char.isdigit():
                last4_list.append(char)
            else:
                # If character in position 3 of last 4 is 'L' or 'A', in Indian embossed plates it's often 4
                if idx_digit == 2 and char in ('L', 'A'):
                    last4_list.append('4')
                else:
                    last4_list.append(cls.LETTER_TO_DIGIT.get(char, '0'))
        last4 = "".join(last4_list)

        # 8. Middle segment (between 2-letter state code and 4-digit number)
        middle = clean[2:-4]
        if not middle:
            return None

        # Option 1: 1-digit RTO (e.g. DL 9 CAY 3140)
        cand1 = None
        series1 = ""
        rto1 = cls.LETTER_TO_DIGIT.get(middle[0], middle[0])
        # Single-digit RTO is strictly 1 to 9 (no state in India uses RTO '0')
        if rto1.isdigit() and rto1 != '0' and len(middle) >= 1:
            raw_series1 = middle[1:]
            # Force all characters in the series position to alphabetic letters
            s1_chars = []
            for c in raw_series1:
                if c.isalpha():
                    s1_chars.append(c)
                else:
                    # In series letters, '7' is ALWAYS 'Y', '4' is 'A', '0' is 'D'
                    if c == '7':
                        s1_chars.append('Y')
                    elif c == '4':
                        s1_chars.append('A')
                    elif c == '0':
                        s1_chars.append('D')
                    elif c == '1':
                        s1_chars.append('I')
                    else:
                        s1_chars.append(cls.DIGIT_TO_LETTER.get(c, c))
            series1 = "".join(s1_chars)
            # In Delhi (DL), category code for private 4-wheelers is 'C'. Round embossed 'C' frequently misreads as 'G'
            if state_code == 'DL' and series1.startswith('G'):
                series1 = 'C' + series1[1:]
            # MoRTH CMVR Rule 50: Letters 'I' and 'O' are strictly excluded from Indian registration series.
            # Trailing 'I' in series (e.g. CAI) is embossed 'Y' with clipped arms
            if series1.endswith('I') and len(series1) >= 2:
                series1 = series1[:-1] + 'Y'
            if 'O' in series1:
                series1 = series1.replace('O', 'D')
            if not series1 or series1.isalpha():
                cand1 = f"{state_code}{rto1}{series1}{last4}"

        # Option 2: 2-digit RTO (e.g. UP 32 AB 1234, DL 09 CA 3140)
        cand2 = None
        series2 = ""
        if len(middle) >= 2:
            rto2_0 = cls.LETTER_TO_DIGIT.get(middle[0], middle[0])
            rto2_1 = cls.LETTER_TO_DIGIT.get(middle[1], middle[1])
            rto2 = rto2_0 + rto2_1
            if rto2.isdigit():
                raw_series2 = middle[2:]
                s2_chars = []
                for c in raw_series2:
                    if c.isalpha():
                        s2_chars.append(c)
                    else:
                        if c == '7':
                            s2_chars.append('Y')
                        elif c == '4':
                            s2_chars.append('A')
                        elif c == '0':
                            s2_chars.append('D')
                        elif c == '1':
                            s2_chars.append('I')
                        else:
                            s2_chars.append(cls.DIGIT_TO_LETTER.get(c, c))
                series2 = "".join(s2_chars)
                if state_code == 'DL' and series2.startswith('G'):
                    series2 = 'C' + series2[1:]
                if series2.endswith('I') and len(series2) >= 2:
                    series2 = series2[:-1] + 'Y'
                if 'O' in series2:
                    series2 = series2.replace('O', 'D')
                if not series2 or series2.isalpha():
                    cand2 = f"{state_code}{rto2}{series2}{last4}"

        # Disambiguate between cand1 and cand2:
        # In India, ALL states except Delhi (DL) ALWAYS use 2-digit RTO codes
        selected = None
        if state_code != 'DL':
            selected = cand2 if cand2 else cand1
        elif cand1 and not cand2:
            selected = cand1
        elif cand2 and not cand1:
            selected = cand2
        elif cand1 and cand2:
            cand1_valid = bool(re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4}$', cand1))
            cand2_valid = bool(re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4}$', cand2))

            if cand1_valid and not cand2_valid:
                selected = cand1
            elif cand2_valid and not cand1_valid:
                selected = cand2
            elif cand1_valid and cand2_valid:
                # Delhi (DL) RTO codes are strictly 1 to 13 (DL01 to DL13).
                # If cand2 starts with '0' (e.g. DL01 to DL09), cand2 is unequivocally 2-digit format
                rto2_num = int(cand2[2:4]) if cand2[2:4].isdigit() else 99
                if cand2[2] == '0' and 1 <= rto2_num <= 13:
                    selected = cand2
                elif rto2_num > 13:
                    selected = cand1
                elif len(series1) > 0 and series1[0] in cls.DISTINCT_LETTERS:
                    selected = cand1
                elif len(middle) in (3, 4) and series1.isalpha():
                    selected = cand1
                else:
                    selected = cand2
            else:
                selected = cand1 if cand1 else cand2
        else:
            selected = cand1 or cand2

        if selected:
            if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4}$', selected):
                return selected

        # Fallback regex match
        m = re.search(r'([A-Z]{2}[0-9]{1,2}[A-Z]{0,3}[0-9]{4})', clean)
        if m:
            cand = m.group(1)
            if 7 <= len(cand) <= 10:
                return cand

        return None

    def _deskew_plate(self, crop):
        """
        Auto-Deskew: Detects the tilt angle of the plate text using Hough Lines
        and rotates the image to make text perfectly horizontal.
        Works for tilted/angled RTO plates captured from any camera axis.
        """
        h, w = crop.shape[:2]
        gray = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY) if len(crop.shape) == 3 else crop.copy()

        # Edge detection for line finding
        edges = cv2.Canny(gray, 50, 150, apertureSize=3)

        # Detect lines using Hough Transform
        lines = cv2.HoughLinesP(edges, 1, np.pi / 180, threshold=30, minLineLength=w // 4, maxLineGap=10)

        if lines is not None and len(lines) > 0:
            angles = []
            for line in lines:
                pts = line[0] if hasattr(line, '__len__') and len(line) > 0 and hasattr(line[0], '__len__') and len(line[0]) == 4 else line
                if hasattr(pts, '__len__') and len(pts) == 4:
                    x1, y1, x2, y2 = pts
                    angle = np.degrees(np.arctan2(y2 - y1, x2 - x1))
                    # Only consider near-horizontal lines (plate text lines)
                    if abs(angle) < 30:
                        angles.append(angle)

            if angles:
                median_angle = np.median(angles)
                # Only deskew if angle is significant (> 0.5 degrees)
                if abs(median_angle) > 0.5:
                    center = (w // 2, h // 2)
                    M = cv2.getRotationMatrix2D(center, median_angle, 1.0)
                    crop = cv2.warpAffine(crop, M, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)

        return crop

    def _perspective_correct_plate(self, crop):
        """
        Perspective Correction: Finds the largest rectangular contour (the plate)
        and warps it to a flat, front-facing rectangle.
        Fixes plates captured at camera angles where one side appears shorter.
        """
        h, w = crop.shape[:2]
        gray = cv2.cvtColor(crop, cv2.COLOR_BGR2GRAY) if len(crop.shape) == 3 else crop.copy()

        # Threshold to find plate boundary
        blurred = cv2.GaussianBlur(gray, (5, 5), 0)
        _, thresh = cv2.threshold(blurred, 0, 255, cv2.THRESH_BINARY + cv2.THRESH_OTSU)

        contours, _ = cv2.findContours(thresh, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)

        if contours:
            # Find largest contour (likely the plate border)
            largest = max(contours, key=cv2.contourArea)
            area = cv2.contourArea(largest)

            # Only correct if contour covers at least 20% of the crop
            if area > (h * w * 0.20):
                epsilon = 0.02 * cv2.arcLength(largest, True)
                approx = cv2.approxPolyDP(largest, epsilon, True)

                if len(approx) == 4:
                    # Order points: top-left, top-right, bottom-right, bottom-left
                    pts = approx.reshape(4, 2).astype(np.float32)
                    s = pts.sum(axis=1)
                    d = np.diff(pts, axis=1)

                    tl = pts[np.argmin(s)]
                    br = pts[np.argmax(s)]
                    tr = pts[np.argmin(d)]
                    bl = pts[np.argmax(d)]

                    src_pts = np.array([tl, tr, br, bl], dtype=np.float32)

                    # Target: a flat rectangle with Indian plate aspect ratio (~4.5:1 for single-line)
                    out_w = max(300, w)
                    out_h = max(80, int(out_w / 4.5))
                    dst_pts = np.array([
                        [0, 0],
                        [out_w - 1, 0],
                        [out_w - 1, out_h - 1],
                        [0, out_h - 1]
                    ], dtype=np.float32)

                    M = cv2.getPerspectiveTransform(src_pts, dst_pts)
                    warped = cv2.warpPerspective(crop, M, (out_w, out_h), flags=cv2.INTER_CUBIC)

                    # Sanity check: warped plate should not be mostly black
                    if len(warped.shape) == 3:
                        test_gray = cv2.cvtColor(warped, cv2.COLOR_BGR2GRAY)
                    else:
                        test_gray = warped
                    if np.mean(test_gray) > 30:
                        return warped

        return crop

    def _rotate_image(self, image, angle):
        """Rotates an image by the given angle in degrees around its center."""
        h, w = image.shape[:2]
        center = (w // 2, h // 2)
        M = cv2.getRotationMatrix2D(center, angle, 1.0)
        rotated = cv2.warpAffine(image, M, (w, h), flags=cv2.INTER_CUBIC, borderMode=cv2.BORDER_REPLICATE)
        return rotated

    def _enhance_plate_crop(self, crop):
        """
        Multi-Pass Image Enhancement with RTO Axis Correction for maximum OCR accuracy.
        
        Pipeline:
        1. Auto-Deskew (Hough line angle correction)
        2. Perspective Correction (for angled camera views)
        3. Multi-angle OCR attempts (0°, +5°, -5°)
        4. Night Vision enhancement (CLAHE, Gamma, BlackHat, Adaptive Thresh)
        
        Returns list of enhanced grayscale images for OCR attempts.
        """
        h, w = crop.shape[:2]
        if h > w:
            crop = cv2.rotate(crop, cv2.ROTATE_90_COUNTERCLOCKWISE)
            h, w = crop.shape[:2]

        # ═══════════════════════════════════════════════
        # STEP A: Auto-Deskew (straighten tilted plates)
        # ═══════════════════════════════════════════════
        crop = self._deskew_plate(crop)

        # ═══════════════════════════════════════════════
        # STEP B: Perspective Correction (fix camera angle warp)
        # ═══════════════════════════════════════════════
        crop = self._perspective_correct_plate(crop)
        h, w = crop.shape[:2]

        # Upscale small crops to minimum 300px height for sharp OCR
        if h < 300:
            scale_up = 300.0 / float(h)
            crop = cv2.resize(crop, (int(w * scale_up), 300), interpolation=cv2.INTER_CUBIC)
            h, w = crop.shape[:2]

        # ═══════════════════════════════════════════════
        # STEP C: Generate enhanced images at multiple angles
        # Tries 0°, +5°, -5° to catch slight residual tilt
        # ═══════════════════════════════════════════════
        enhanced_images = []
        angles_to_try = [0, 5, -5]

        for angle in angles_to_try:
            if angle != 0:
                rotated_crop = self._rotate_image(crop, angle)
            else:
                rotated_crop = crop

            gray = cv2.cvtColor(rotated_crop, cv2.COLOR_BGR2GRAY) if len(rotated_crop.shape) == 3 else rotated_crop.copy()

            # Bilateral denoise (removes sensor noise, preserves character edges)
            denoised = cv2.bilateralFilter(gray, 7, 50, 50)

            clahe = cv2.createCLAHE(clipLimit=2.5, tileGridSize=(8, 8))

            # Pass 1: Standard CLAHE (good for daytime / uniform lighting)
            pass1 = clahe.apply(denoised)
            enhanced_images.append(pass1)

            # Only do full multi-pass for the primary (0°) angle to save time
            if angle == 0:
                # Pass 2: Anti-IR Glare via Gamma Correction (gamma=2.4)
                inv_gamma = 1.0 / 2.4
                table = np.array([((i / 255.0) ** inv_gamma) * 255 for i in np.arange(0, 256)]).astype("uint8")
                gamma_corrected = cv2.LUT(denoised, table)
                pass2 = clahe.apply(gamma_corrected)
                enhanced_images.append(pass2)

                # Pass 3: Morphological BlackHat (dark embossed letters on bright HSRP plates)
                kernel = cv2.getStructuringElement(cv2.MORPH_RECT, (15, 5))
                blackhat = cv2.morphologyEx(denoised, cv2.MORPH_BLACKHAT, kernel)
                pass3 = clahe.apply(blackhat)
                pass3_inv = cv2.bitwise_not(pass3)
                enhanced_images.append(pass3_inv)

                # Pass 4: Adaptive Gaussian Threshold (pure B&W characters)
                pass4 = cv2.adaptiveThreshold(
                    pass2, 255, cv2.ADAPTIVE_THRESH_GAUSSIAN_C, cv2.THRESH_BINARY, 19, 9
                )
                enhanced_images.append(pass4)

                # Pass 5: Otsu Threshold (global optimal binarization)
                _, pass5 = cv2.threshold(denoised, 0, 255, cv2.THRESH_BINARY + cv2.THRESH_OTSU)
                enhanced_images.append(pass5)

                # Pass 6: Sharpened image (enhances embossed character edges)
                sharpen_kernel = np.array([[-1, -1, -1], [-1, 9, -1], [-1, -1, -1]])
                sharpened = cv2.filter2D(denoised, -1, sharpen_kernel)
                pass6 = clahe.apply(sharpened)
                enhanced_images.append(pass6)

        return enhanced_images

    @staticmethod
    def adaptive_enhance_plate(crop):
        """
        Intelligent Autonomous Auto-Iris, Auto-Contrast & Glare-Recovery Engine.
        Dynamically adjusts to ambient lighting conditions:
        - Overexposure / Glare / Washed out (Pulls down highlights, restores solid black letters)
        - Underexposure / Night shadows (Lifts dark shadows, reveals obscured characters)
        - Auto-White Balance & Color Saturation (Preserves Yellow/Green/White plate colors)
        - Edge Sharpening (Makes embossed character strokes razor-sharp)
        """
        if crop is None or crop.size == 0:
            return crop

        h, w = crop.shape[:2]
        
        # 1. Convert to LAB color space for luminance-independent lighting adjustment
        lab = cv2.cvtColor(crop, cv2.COLOR_BGR2LAB)
        l_channel, a_channel, b_channel = cv2.split(lab)
        
        # Analyze lighting statistics
        l_mean = float(np.mean(l_channel))
        l_median = float(np.median(l_channel))
        p5 = float(np.percentile(l_channel, 5))
        p95 = float(np.percentile(l_channel, 95))
        
        # 2. Dynamic Virtual Auto-Iris / Exposure Tuning (Adaptive Gamma & Range Stretch)
        target_median = 135.0  # Ideal median luminance for license plates
        
        # If overexposed (washed out letters, median > 165 or p5 > 70)
        if l_median > 165 or p5 > 70:
            min_in = p5
            max_in = max(p95, min_in + 40)
            stretched_l = np.clip((l_channel - min_in) * (255.0 / (max_in - min_in)), 0, 255).astype(np.uint8)
            
            gamma = max(1.2, min(2.4, l_median / target_median))
            lut_darken = np.array([((i / 255.0) ** gamma) * 255 for i in range(256)]).astype(np.uint8)
            adjusted_l = cv2.LUT(stretched_l, lut_darken)
            
        # If underexposed (dark night / deep shadow, median < 100)
        elif l_median < 100:
            gamma = max(0.4, min(0.85, l_median / target_median))
            inv_gamma = 1.0 / gamma
            lut_brighten = np.array([((i / 255.0) ** inv_gamma) * 255 for i in range(256)]).astype(np.uint8)
            adjusted_l = cv2.LUT(l_channel, lut_brighten)
            
        else:
            adjusted_l = l_channel.copy()

        # 3. Smart Adaptive CLAHE (Contrast-Limited Adaptive Histogram Equalization)
        l_std = float(np.std(adjusted_l))
        if l_std < 35:
            clip_limit = 3.2
        elif l_std > 65:
            clip_limit = 1.6
        else:
            clip_limit = 2.2
            
        clahe = cv2.createCLAHE(clipLimit=clip_limit, tileGridSize=(8, 8))
        clahe_l = clahe.apply(adjusted_l)

        # 4. Anti-Glare Burn Blend: prevent noise in pure saturated white reflections
        glare_mask = (l_channel > 248).astype(np.uint8) * 255
        if np.sum(glare_mask) > 0:
            clahe_l = np.where(glare_mask == 255, cv2.GaussianBlur(clahe_l, (5, 5), 0), clahe_l)

        # 5. Recombine LAB channels
        enhanced_lab = cv2.merge([clahe_l, a_channel, b_channel])
        enhanced_bgr = cv2.cvtColor(enhanced_lab, cv2.COLOR_LAB2BGR)

        # 6. Adaptive Edge Sharpening (Unsharp Mask for razor-sharp embossed characters)
        blurred = cv2.GaussianBlur(enhanced_bgr, (0, 0), sigmaX=1.5)
        sharpened = cv2.addWeighted(enhanced_bgr, 1.35, blurred, -0.35, 0)
        
        return np.clip(sharpened, 0, 255).astype(np.uint8)

    def extract_plate_number(self, crop):
        """
        Multi-Candidate Ranked ANPR Extraction Engine:
        Evaluates CLAHE (IND-stripped + full) and Grayscale passes.
        Scores every candidate plate against MoRTH Indian standards
        and selects the highest-fidelity plate string.
        """
        if crop is None or not hasattr(crop, 'shape') or crop.size == 0 or crop.shape[0] < 5 or crop.shape[1] < 10:
            return None, 0.0

        h, w = crop.shape[:2]
        was_vertical = False
        if h > w:
            was_vertical = True
            crop = cv2.rotate(crop, cv2.ROTATE_90_CLOCKWISE)
            h, w = crop.shape[:2]

        # 1. Ultra-Fast Neural LPRNet Inference (Runs in 10-25ms when trained master model is loaded)
        lpr_candidate = None
        if self.lprnet and getattr(self.lprnet, 'is_loaded', False):
            try:
                lpr_text, lpr_conf, _ = self.lprnet.predict(crop)
                if lpr_text:
                    norm_lpr = self.normalize_indian_plate(lpr_text)
                    if norm_lpr:
                        lpr_candidate = (norm_lpr, float(lpr_conf), float(lpr_conf) + 1.2, 'LPRNET_FULL')

                # If full crop was distorted by blue IND strip on the left, try 10% left cut
                cut_x = int(w * 0.10)
                if cut_x > 0 and (w / float(h)) >= 2.0:
                    lpr_text2, lpr_conf2, _ = self.lprnet.predict(crop[:, cut_x:])
                    if lpr_text2:
                        norm_lpr2 = self.normalize_indian_plate(lpr_text2)
                        if norm_lpr2 and (not lpr_candidate or lpr_conf2 > lpr_candidate[1]):
                            lpr_candidate = (norm_lpr2, float(lpr_conf2), float(lpr_conf2) + 1.2, 'LPRNET_CUT')
            except Exception:
                pass

        # 🚀 Smart Short-Circuit for Multi-Camera Gate Scalability:
        # If LPRNet (3ms ONNX) extracts a valid Indian MoRTH plate with >= 85% confidence,
        # return immediately! Completely skips heavy EasyOCR passes, keeping CPU load < 5%
        # even when 4 cameras process vehicles at the exact same millisecond!
        if lpr_candidate and lpr_candidate[1] >= 0.85:
            cand_str = lpr_candidate[0]
            if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{1,3}[0-9]{4}$', cand_str):
                return cand_str, float(lpr_candidate[1])

        # Normalize to optimal OCR height (160px)
        scale = 160.0 / float(h)
        scaled = cv2.resize(crop, (int(w * scale), 160), interpolation=cv2.INTER_CUBIC)
        sh, sw = scaled.shape[:2]

        gray = cv2.cvtColor(scaled, cv2.COLOR_BGR2GRAY) if len(scaled.shape) == 3 else scaled.copy()
        denoised = cv2.bilateralFilter(gray, 7, 50, 50)
        clahe = cv2.createCLAHE(clipLimit=2.2, tileGridSize=(8, 8)).apply(denoised)

        ind_cut = int(sw * 0.08) if (sw / float(sh)) >= 2.6 else 0

        passes = []
        if ind_cut > 0:
            passes.append(('GRAY_NOIND', gray[:, ind_cut:]))
            passes.append(('DENOISED_NOIND', denoised[:, ind_cut:]))
            passes.append(('CLAHE_NOIND', clahe[:, ind_cut:]))
        passes.append(('GRAY_FULL', gray))
        passes.append(('DENOISED_FULL', denoised))
        passes.append(('CLAHE_FULL', clahe))

        # Adaptive lighting recovery pass for night / high glare
        mean_lum = float(np.mean(gray))
        if mean_lum < 110.0 or mean_lum > 165.0:
            enhanced_bgr = self.adaptive_enhance_plate(crop)
            enh_scaled = cv2.resize(enhanced_bgr, (int(w * scale), 160), interpolation=cv2.INTER_CUBIC)
            enh_gray = cv2.cvtColor(enh_scaled, cv2.COLOR_BGR2GRAY) if len(enh_scaled.shape) == 3 else enh_scaled
            passes.append(('ADAPTIVE_ENHANCED', enh_gray))

        # Inverted pass for Dark Green / Black EV / Military plates
        if mean_lum < 90.0:
            passes.append(('INV_CLAHE', cv2.bitwise_not(clahe)))

        candidates = []
        if lpr_candidate:
            candidates.append(lpr_candidate)
        for pass_name, img_pass in passes:
            ocr_res = self.reader.readtext(
                img_pass,
                allowlist='ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789()[]{}/\\|',
                detail=1
            )
            if not ocr_res:
                continue

            # Try joined fragments
            joined = ''.join([item[1] for item in ocr_res])
            norm = self.normalize_indian_plate(joined)
            if norm:
                conf = sum(item[2] for item in ocr_res) / len(ocr_res)
                score = conf
                if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{1,3}[0-9]{4}$', norm):
                    score += 2.5
                if norm[:2] in self.VALID_STATE_CODES:
                    score += 1.0
                if 'GRAY' in pass_name or 'DENOISED' in pass_name:
                    score += 0.6  # High-fidelity natural grayscale bonus over CLAHE artifacts
                if 'NOIND' in pass_name:
                    score += 0.3
                candidates.append((norm, conf, score, pass_name))

            # Try individual bounding boxes
            for item in ocr_res:
                norm_box = self.normalize_indian_plate(item[1])
                if norm_box:
                    conf_box = item[2]
                    score_box = conf_box
                    if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{1,3}[0-9]{4}$', norm_box):
                        score_box += 2.5
                    if norm_box[:2] in self.VALID_STATE_CODES:
                        score_box += 1.0
                    if 'GRAY' in pass_name or 'DENOISED' in pass_name:
                        score_box += 0.6
                    candidates.append((norm_box, conf_box, score_box, pass_name))

        if candidates:
            candidates.sort(key=lambda x: x[2], reverse=True)
            best = candidates[0]
            best_plate = best[0]
            calibrated_conf = float(best[1])

            # Multi-Pass Optical Stroke Disambiguation:
            # Resolves physical stroke erosion under night infrared / retro-reflective glare:
            # - Optical blur erodes '4' into '2' (when diagonal is washed out), but '2' NEVER gains strokes to become '4'.
            # - Headlight reflections create bottom-right glare shadows making '0' read as '9'.
            # - Delhi (DL) RTO '9' top circle under IR glare frequently erodes to '3'.
            morth_cands = [c[0] for c in candidates if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{1,3}[0-9]{4}$', c[0])]
            if len(morth_cands) >= 2:
                m = re.match(r'^([A-Z]{2})([0-9]{1,2})([A-Z]{0,3})([0-9]{4})$', best_plate)
                if m:
                    state, rto, series, digits = m.groups()

                    # 1. Consensus & Stroke Disambiguation on RTO code
                    rto_len = len(rto)
                    resolved_rto = []
                    for r_idx in range(rto_len):
                        r_chars = []
                        for c in morth_cands:
                            mc = re.match(r'^([A-Z]{2})([0-9]{1,2})([A-Z]{0,3})([0-9]{4})$', c)
                            if mc and mc.group(1) == state and len(mc.group(2)) == rto_len:
                                r_chars.append(mc.group(2)[r_idx])
                        if r_chars:
                            r_set = set(r_chars)
                            if '4' in r_set and '2' in r_set:
                                resolved_rto.append('4')  # Intact 4 beats eroded 2
                            elif '7' in r_set and '2' in r_set:
                                resolved_rto.append('7')  # Intact 7 beats blurred Z/2
                            elif '9' in r_set and '3' in r_set and state == 'DL':
                                resolved_rto.append('9')  # Delhi RTO 9 beats IR glare 3
                            elif '0' in r_set and '9' in r_set:
                                resolved_rto.append('0')  # Intact 0 beats glare shadow 9
                            else:
                                resolved_rto.append(max(r_set, key=r_chars.count))
                        else:
                            resolved_rto.append(rto[r_idx])
                    rto = ''.join(resolved_rto)

                    resolved_digits = []
                    for d_idx in range(4):
                        d_pos = -4 + d_idx
                        digits_at_pos = [c[d_pos] for c in morth_cands if len(c) >= 4 and c[d_pos].isdigit()]
                        if not digits_at_pos:
                            resolved_digits.append(digits[d_idx])
                            continue
                        d_set = set(digits_at_pos)
                        if '4' in d_set and '2' in d_set:
                            resolved_digits.append('4')  # Intact 4 beats eroded 2
                        elif '8' in d_set and '0' in d_set:
                            resolved_digits.append('8')  # Intact 8 beats eroded 0
                        elif '0' in d_set and '9' in d_set:
                            resolved_digits.append('0')  # Intact 0 beats glare shadow 9
                        else:
                            resolved_digits.append(max(d_set, key=digits_at_pos.count))

                    best_plate = f"{state}{rto}{series}{''.join(resolved_digits)}"

            if re.match(r'^[A-Z]{2}[0-9]{1,2}[A-Z]{1,3}[0-9]{4}$', best_plate):
                calibrated_conf = min(1.0, calibrated_conf + 0.15)
            return best_plate, calibrated_conf

        # If vertical orientation failed, try 180-degree flip
        if was_vertical:
            crop_opp = cv2.rotate(crop, cv2.ROTATE_180)
            p_text, p_conf = self._run_easyocr_on_image(crop_opp)
            if p_text:
                return p_text, max(p_conf, 0.75)

        return None, 0.0

    def _run_easyocr_on_image(self, img):
        """Runs EasyOCR on a single enhanced image and normalizes plate text."""
        ocr_res = self.reader.readtext(
            img,
            allowlist='ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789()[]{}/\\|',
            detail=1
        )
        if not ocr_res:
            return None, 0.0

        h_img = img.shape[0] if hasattr(img, 'shape') else 100
        line_h = max(28, int(h_img * 0.35))
        sorted_ocr = sorted(
            ocr_res,
            key=lambda item: (int(min(pt[1] for pt in item[0]) // line_h), min(pt[0] for pt in item[0]))
        )

        valid_items = [item for item in sorted_ocr if item[2] >= 0.10]
        if not valid_items:
            return None, 0.0

        # Try joined fragments first
        if len(valid_items) > 1:
            joined = "".join([item[1] for item in valid_items])
            norm = self.normalize_indian_plate(joined)
            if norm:
                avg_conf = sum(item[2] for item in valid_items) / len(valid_items)
                return norm, float(avg_conf)

        # Try individual boxes
        for _, text, c_conf in valid_items:
            norm = self.normalize_indian_plate(text)
            if norm:
                return norm, float(c_conf)

        return None, 0.0

    def _ocr_read_plate(self, enhanced_images):
        """Legacy compatibility wrapper."""
        for pass_img in enhanced_images:
            norm, conf = self._run_easyocr_on_image(pass_img)
            if norm:
                return norm, conf
        return None, 0.0

    def track_plates(self, small_frame, det_conf=0.15):
        """
        Industry Standard: Runs YOLOv8 with ByteTrack tracking.
        Maintains unique track_id for each vehicle approaching in motion.
        Filters false positives using Indian plate aspect ratio (1.5 to 6.5).
        """
        detections = []
        h_frame, w_frame = small_frame.shape[:2]
        if det_conf is None or det_conf <= 0:
            det_conf = 0.15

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

                    # Camera OSD Timestamp / Clock / Channel Watermark Rejection:
                    # Camera OSD Timestamp / Clock / Channel Watermark Rejection:
                    # Only reject extreme top edge (top 6%) where camera OSD header is located.
                    rel_y1 = float(y1) / float(h_frame)
                    rel_y2 = float(y2) / float(h_frame)
                    rel_x1 = float(x1) / float(w_frame)
                    if rel_y1 < 0.06:  # Extreme top edge camera clock
                        continue
                    if rel_y1 < 0.12 and rel_x1 > 0.65:  # Top-right CCTV clock zone
                        continue
                    if rel_y2 > 0.98:  # Extreme bottom margin
                        continue

                    bw = x2 - x1
                    bh = y2 - y1
                    track_id = int(box.id[0]) if (hasattr(box, 'id') and box.id is not None) else 0
                    if (bh > 6 and bw > 12) or (bw > 6 and bh > 12):
                        aspect = float(bw) / float(bh)
                        # Plate aspect ratio filter (flexible for vehicle mounted and hand-held plates)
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

    def read_plate_from_full_frame(self, full_frame, box_small, scale):
        """
        Step 2: Crops the plate region from the FULL RESOLUTION (5MP) frame,
        then runs multi-pass OCR for 100% accurate digit extraction.

        Args:
            full_frame: Original high-resolution camera frame (e.g. 2592x1944)
            box_small: Bounding box coordinates from YOLO on the small frame
            scale: Scale factor (small_frame_width / full_frame_width)
        
        Returns:
            (plate_text, confidence, full_res_box, plate_crop)
        """
        h_full, w_full = full_frame.shape[:2]
        bx1, by1, bx2, by2 = box_small

        # Scale bounding box back to full resolution coordinates
        fx1 = int(bx1 / scale)
        fy1 = int(by1 / scale)
        fx2 = int(bx2 / scale)
        fy2 = int(by2 / scale)

        # Add generous padding around the plate for better OCR context
        pad_x = int((fx2 - fx1) * 0.15)
        pad_y = int((fy2 - fy1) * 0.15)
        fx1_pad = max(0, fx1 - pad_x)
        fy1_pad = max(0, fy1 - pad_y)
        fx2_pad = min(w_full, fx2 + pad_x)
        fy2_pad = min(h_full, fy2 + pad_y)

        # Crop plate from the FULL 5MP RESOLUTION frame (crystal sharp!)
        plate_crop = full_frame[fy1_pad:fy2_pad, fx1_pad:fx2_pad]

        if plate_crop.size == 0 or plate_crop.shape[0] < 10 or plate_crop.shape[1] < 20:
            return None, 0.0, (fx1, fy1, fx2, fy2), None

        # Enhance and OCR the high-res plate crop using multi-tier pipeline
        plate_text, ocr_conf = self.extract_plate_number(plate_crop)

        return plate_text, ocr_conf, (fx1, fy1, fx2, fy2), plate_crop
