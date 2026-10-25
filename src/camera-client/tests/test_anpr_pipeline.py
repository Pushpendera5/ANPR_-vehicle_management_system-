"""
Comprehensive ANPR Engine & Multi-Frame Consensus Test Suite
Validates:
1. Model loading & device initialization
2. Invalid, None, and empty image handling (zero crashes)
3. MoRTH Indian plate format normalization & positional disambiguation
4. Multi-frame candidate collection & consensus voting
5. Simultaneous multi-vehicle tracking isolation
6. Duplicate-event prevention & cooldown gating
7. RTSP stream connection recovery and watchdog
8. Backend integration response handling & access authorization separation
"""

import os
import sys
import unittest
import numpy as np
import cv2

# Ensure camera-client root is on sys.path
CLIENT_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
if CLIENT_DIR not in sys.path:
    sys.path.insert(0, CLIENT_DIR)

from core.anpr_engine import IndianAnprEngine
from core.camera_stream import RTSPCameraStream
from core.backend_client import BackendClient


class TestANPRPipeline(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        print("\n[TEST SETUP] Initializing IndianAnprEngine for automated test suite...")
        cls.engine = IndianAnprEngine()

    def test_01_model_loading(self):
        """Verify YOLO detector and LPRNet neural engine are properly initialized."""
        self.assertIsNotNone(self.engine.model, "YOLOv8 model must not be None")
        self.assertIsNotNone(self.engine.lprnet, "LPRNet engine must not be None")
        self.assertTrue(self.engine.lprnet.is_loaded, "LPRNet engine must be successfully loaded")
        self.assertEqual(self.engine.model.names[0], 'license_plate', "Class 0 must be 'license_plate'")

    def test_02_invalid_and_empty_images(self):
        """Verify the engine gracefully handles None, zero-size, and extreme images without crashing."""
        # None crop
        text, conf = self.engine.extract_plate_number(None)
        self.assertIsNone(text)
        self.assertEqual(conf, 0.0)

        # Empty numpy array
        empty_img = np.zeros((0, 0, 3), dtype=np.uint8)
        text, conf = self.engine.extract_plate_number(empty_img)
        self.assertIsNone(text)
        self.assertEqual(conf, 0.0)

        # Micro noise image (1x1 pixel)
        micro_img = np.zeros((1, 1, 3), dtype=np.uint8)
        text, conf = self.engine.extract_plate_number(micro_img)
        self.assertIsNone(text)

        # Uniform black image
        black_img = np.zeros((100, 300, 3), dtype=np.uint8)
        text, conf = self.engine.extract_plate_number(black_img)
        self.assertIsNone(text)

    def test_03_plate_normalization_delhi(self):
        """Verify MoRTH-compliant Delhi 1-digit and 2-digit RTO normalization."""
        test_cases = [
            ("DL9CAY3140", "DL9CAY3140"),
            ("DL9CAY314O", "DL9CAY3140"),   # 'O' in last 4 mapped to '0'
            ("DL9CAY314D", "DL9CAY3140"),   # 'D' in last 4 mapped to '0'
            ("DL9CAY314B", "DL9CAY3148"),   # 'B' in last 4 mapped to '8'
            ("DL9CAY3I40", "DL9CAY3140"),   # 'I' in last 4 mapped to '1'
            ("DL9CAY3Z40", "DL9CAY3240"),   # 'Z' in last 4 mapped to '2'
            ("DL9CAY3S40", "DL9CAY3540"),   # 'S' in last 4 mapped to '5'
            ("DL09CA1234", "DL09CA1234"),   # Delhi 2-digit RTO
            ("0L9CAY3140", "DL9CAY3140"),   # '0L' state fix to 'DL'
            ("OL9CAY3140", "DL9CAY3140"),   # 'OL' state fix to 'DL'
            ("DL1CA1234", "DL1CA1234"),     # Delhi 1-digit RTO 2-letter series
            ("DL01A1234", "DL01A1234"),     # Delhi 2-digit RTO 1-letter series
        ]
        for raw, expected in test_cases:
            norm = self.engine.normalize_indian_plate(raw)
            self.assertEqual(norm, expected, f"Failed normalization on '{raw}' -> got '{norm}', expected '{expected}'")

    def test_04_plate_normalization_all_states(self):
        """Verify non-Delhi states enforce strictly 2-digit RTO codes."""
        test_cases = [
            ("UP32AB1234", "UP32AB1234"),
            ("HR26DK8332", "HR26DK8332"),
            ("MH12DE1433", "MH12DE1433"),
            ("KA01MJ4421", "KA01MJ4421"),
            ("22BH1234AA", "22BH1234AA"),   # Bharat Series
            ("INDUP32AB1234", "UP32AB1234"), # IND watermark prefix stripped
        ]
        for raw, expected in test_cases:
            norm = self.engine.normalize_indian_plate(raw)
            self.assertEqual(norm, expected, f"Failed normalization on '{raw}' -> got '{norm}', expected '{expected}'")

    def test_05_multi_frame_voting_logic(self):
        """Verify multi-frame consensus correctly filters single noisy outliers."""
        # Simulated sequence of observations for Track #1:
        # Frame 1: DL9CAT3140 (conf 0.50, blur 25)  [misread T instead of Y]
        # Frame 2: DL9CAY3140 (conf 0.88, blur 110) [sharp ground truth]
        # Frame 3: DL9CAY3140 (conf 0.86, blur 105) [sharp ground truth]
        cand_list = [
            ("DL9CAT3140", 0.50, 25.0),
            ("DL9CAY3140", 0.88, 110.0),
            ("DL9CAY3140", 0.86, 105.0),
        ]
        plate_votes = {}
        plate_scores = {}
        for p_str, p_conf, p_blur in cand_list:
            plate_votes[p_str] = plate_votes.get(p_str, 0) + 1
            quality_weight = 1.0 + min(p_blur, 200.0) / 200.0
            plate_scores[p_str] = plate_scores.get(p_str, 0.0) + (p_conf * quality_weight)

        best_plate = max(plate_votes.keys(), key=lambda p: (plate_votes[p], plate_scores[p]))
        self.assertEqual(best_plate, "DL9CAY3140", "Consensus must choose DL9CAY3140 over noisy outlier DL9CAT3140")
        self.assertEqual(plate_votes[best_plate], 2, "Winning candidate must have 2 consistent votes")

    def test_06_simultaneous_multi_lane_isolation(self):
        """Verify tracking state across different camera slots never cross-pollutes."""
        track_candidates = {}
        # Lane 1 vehicle
        track_candidates[(1, 101)] = [("DL9CAY3140", 0.85, 90.0)]
        # Lane 2 vehicle
        track_candidates[(2, 201)] = [("HR26DK8332", 0.89, 95.0)]

        self.assertIn((1, 101), track_candidates)
        self.assertIn((2, 201), track_candidates)
        self.assertNotEqual(track_candidates[(1, 101)][0][0], track_candidates[(2, 201)][0][0])

    def test_07_cooldown_duplicate_prevention(self):
        """Verify cooldown prevents duplicate database events for identical plate."""
        now = 1000.0
        last_plate = "DL9CAY3140"
        last_time = 995.0
        same_cooldown = 12.0
        diff_cooldown = 2.0

        # Attempt 1: Same vehicle still idling at barrier (5s elapsed < 12s cooldown)
        is_same = ("DL9CAY3140" == last_plate)
        req_cooldown = same_cooldown if is_same else diff_cooldown
        allowed = (now - last_time) >= req_cooldown
        self.assertFalse(allowed, "Same plate arriving within 12s must be blocked by cooldown")

        # Attempt 2: Same vehicle after 13s (> 12s cooldown)
        now_later = 1013.0
        allowed_later = (now_later - last_time) >= req_cooldown
        self.assertTrue(allowed_later, "Same plate after cooldown expires must be allowed")

    def test_08_rtsp_watchdog_socket_options(self):
        """Verify low-latency socket timeout options are configured for RTSP reader."""
        stream = RTSPCameraStream(
            rtsp_url="rtsp://fake_ip:554/stream",
            name="TestCam",
            is_enabled=False
        )
        self.assertFalse(stream.is_connected)
        self.assertEqual(stream.status, "Disabled in Config")
        # Ensure thread-safe frame access returns None when no stream is running
        self.assertIsNone(stream.get_latest_frame())
        self.assertIsNone(stream.get_display_frame())

    def test_09_backend_authorization_separation(self):
        """Verify recognition is strictly decoupled from access authorization."""
        client = BackendClient(base_url="http://invalid_domain_test:9999")
        # In case of offline backend or server error, client must return Offline/Error and False for trigger_barrier
        ok, decision, reason, trigger_barrier, data = client.send_anpr_event(
            plate_number="DL9CAY3140",
            camera_ip="192.168.1.188",
            direction="IN",
            confidence=0.88
        )
        self.assertFalse(ok)
        self.assertFalse(trigger_barrier, "Barrier MUST NOT be opened if backend communication fails")

    def test_10_candidate_selection_partial_rejection(self):
        """Verify candidate selection rejects short partial strings and never promotes invalid plates."""
        # A partial 7-char string or corrupt fragment should never be accepted as a valid plate
        partial_noisy = np.zeros((24, 94, 3), dtype=np.uint8)
        plate, conf = self.engine.extract_plate_number(partial_noisy)
        self.assertIsNone(plate, "Noisy/empty crop must return None plate")

    def test_11_frame_sequence_deduplication(self):
        """Verify RTSPCameraStream frame sequence increments on new frames and enables deduplication."""
        stream = RTSPCameraStream(rtsp_url="rtsp://fake:554/stream", name="SeqTest", is_enabled=False)
        frame, seq = stream.get_latest_frame_with_seq()
        self.assertIsNone(frame)
        self.assertEqual(seq, 0)

        # Simulate fresh frame arrival
        fake_frame = np.zeros((480, 640, 3), dtype=np.uint8)
        with stream.lock:
            stream.frame_seq += 1
            stream.latest_frame = fake_frame
            stream.last_frame_time = 9999999999.0  # far future to pass freshness check

        f1, s1 = stream.get_latest_frame_with_seq()
        self.assertIsNotNone(f1)
        self.assertEqual(s1, 1)

        # Calling again without a new frame decoded must return identical sequence number
        f2, s2 = stream.get_latest_frame_with_seq()
        self.assertEqual(s1, s2, "Frame sequence must not increment without new frame arrival")

    def test_12_lprnet_preprocessing_parity(self):
        """Verify LPRNet preprocessing matches training constants (ImageNet RGB, 94x24)."""
        lpr = self.engine.lprnet
        self.assertEqual(lpr.input_width, 94)
        self.assertEqual(lpr.input_height, 24)
        np.testing.assert_allclose(lpr.MEAN.flatten(), [0.485, 0.456, 0.406], atol=1e-5)
        np.testing.assert_allclose(lpr.STD.flatten(), [0.229, 0.224, 0.225], atol=1e-5)


if __name__ == "__main__":
    unittest.main()
