"""
Self-Contained Indian LPRNet Inference Engine
Fast C++ ONNX Runtime inference (~3-5ms) with PyTorch fallback.
Trained specifically for Indian High Security Registration Plates (HSRP).
"""

import os
import time
import numpy as np
import cv2

CHARS = [
    '0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
    'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
    'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
    'U', 'V', 'W', 'X', 'Y', 'Z'
]
CHAR_DICT = {c: i for i, c in enumerate(CHARS)}
NUM_CLASSES = len(CHARS) + 1  # 36 alphanumeric + 1 CTC blank


import torch
import torch.nn as nn
import torch.nn.functional as F

class SmallBasicBlock1M(nn.Module):
    def __init__(self, ch_in, ch_out):
        super().__init__()
        self.block = nn.Sequential(
            nn.Conv2d(ch_in, ch_out // 4, 1),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out // 4, (3, 1), padding=(1, 0)),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out // 4, (1, 3), padding=(0, 1)),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out, 1),
        )
    def forward(self, x): return x + self.block(x)

class SmallBasicBlock(nn.Module):
    def __init__(self, ch_in, ch_out):
        super().__init__()
        self.block = nn.Sequential(
            nn.Conv2d(ch_in, ch_out // 4, kernel_size=1),
            nn.BatchNorm2d(ch_out // 4),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out // 4, kernel_size=(3, 1), padding=(1, 0)),
            nn.BatchNorm2d(ch_out // 4),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out // 4, kernel_size=(1, 3), padding=(0, 1)),
            nn.BatchNorm2d(ch_out // 4),
            nn.ReLU(inplace=True),
            nn.Conv2d(ch_out // 4, ch_out, kernel_size=1),
            nn.BatchNorm2d(ch_out)
        )
    def forward(self, x): return x + self.block(x)

class MasterLPRNet1M(nn.Module):
    """Modern 1M-Trained Indian LPRNet without heavy STN dense layer (211k params, ~870 KB)"""
    def __init__(self, class_num=NUM_CLASSES):
        super().__init__()
        self.class_num = class_num
        self.backbone = nn.Sequential(
            nn.Conv2d(3, 64, 3, stride=1, padding=1),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            nn.MaxPool2d((3, 3), stride=(1, 1)),
            SmallBasicBlock1M(64, 64),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            nn.MaxPool2d((3, 3), stride=(2, 1)),
            SmallBasicBlock1M(64, 64),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            SmallBasicBlock1M(64, 64),
            nn.BatchNorm2d(64),
            nn.ReLU(inplace=True),
            nn.MaxPool2d((3, 3), stride=(2, 1)),
            nn.Dropout(0.2),
            nn.Conv2d(64, 256, (4, 1)),
            nn.BatchNorm2d(256),
            nn.ReLU(inplace=True),
            nn.Dropout(0.3),
            nn.Conv2d(256, class_num, (1, 13), padding=(0, 6)),
            nn.BatchNorm2d(class_num),
            nn.ReLU(inplace=True),
        )
        self.container = nn.Sequential(
            nn.Conv2d(64 + 64 + 64 + class_num, class_num, 1)
        )

    def forward(self, x):
        f1 = self.backbone[:3](x)
        f2 = self.backbone[3:7](f1)
        f3 = self.backbone[7:14](f2)
        f4 = self.backbone[14:](f3)
        p1 = F.adaptive_avg_pool2d(f1, (1, f4.size(3)))
        p2 = F.adaptive_avg_pool2d(f2, (1, f4.size(3)))
        p3 = F.adaptive_avg_pool2d(f3, (1, f4.size(3)))
        feat = torch.cat([p1, p2, p3, f4], dim=1)
        logits = self.container(feat)
        return logits.squeeze(2)

class MasterLPRNetSTN(nn.Module):
    """Legacy 4.8MB STN LPRNet Architecture (1.2M params)"""
    def __init__(self, num_classes=NUM_CLASSES):
        super().__init__()
        self.stn = nn.Sequential(
            nn.Conv2d(3, 32, kernel_size=3, padding=1),
            nn.ReLU(True),
            nn.MaxPool2d(2, 2),
            nn.Conv2d(32, 64, kernel_size=3, padding=1),
            nn.ReLU(True),
            nn.AdaptiveAvgPool2d((6, 24))
        )
        self.fc_loc = nn.Sequential(
            nn.Linear(64 * 6 * 24, 64),
            nn.ReLU(True),
            nn.Linear(64, 6)
        )
        self.fc_loc[2].weight.data.zero_()
        self.fc_loc[2].bias.data.copy_(torch.tensor([1, 0, 0, 0, 1, 0], dtype=torch.float))

        self.backbone = nn.Sequential(
            nn.Conv2d(3, 64, kernel_size=3, stride=1, padding=1),
            nn.BatchNorm2d(64),
            nn.ReLU(True),
            nn.MaxPool2d(kernel_size=(3, 3), stride=(1, 1)),
            SmallBasicBlock(64, 64),
            nn.Conv2d(64, 128, kernel_size=3, stride=(1, 2)),
            nn.BatchNorm2d(128),
            nn.ReLU(True),
            SmallBasicBlock(128, 128),
            nn.Conv2d(128, 256, kernel_size=(3, 3), stride=(2, 1)),
            nn.BatchNorm2d(256),
            nn.ReLU(True),
            SmallBasicBlock(256, 256),
            nn.Dropout(0.3),
            nn.Conv2d(256, num_classes, kernel_size=(1, 13), padding=(0, 6)),
            nn.BatchNorm2d(num_classes),
            nn.ReLU(True)
        )
        self.container = nn.Sequential(
            nn.Conv2d(num_classes, num_classes, kernel_size=(9, 1)),
        )

    def forward(self, x):
        xs = self.stn(x)
        xs = xs.view(xs.size(0), -1)
        theta = self.fc_loc(xs).view(-1, 2, 3)
        grid = nn.functional.affine_grid(theta, x.size(), align_corners=False)
        x_rect = nn.functional.grid_sample(x, grid, align_corners=False)
        feat = self.backbone(x_rect)
        logits = self.container(feat)
        return logits.squeeze(2)

MasterLPRNet = MasterLPRNet1M

class IndianLPRNetEngine:
    def __init__(self, model_path=None, use_onnx=True):
        self.use_onnx = use_onnx
        self.model_path = model_path
        self.session = None
        self.torch_model = None
        self.input_width = 94
        self.input_height = 24

        if self.model_path is None:
            import sys
            curr_dir = os.path.dirname(os.path.abspath(__file__))
            client_root = os.path.dirname(curr_dir)
            exe_dir = os.path.dirname(sys.executable) if getattr(sys, 'frozen', False) else client_root
            
            candidates = [
                os.path.join(exe_dir, "checkpoints", "lprnet_indian_master.onnx"),
                os.path.join(client_root, "checkpoints", "lprnet_indian_master.onnx"),
                os.path.join(curr_dir, "checkpoints", "lprnet_indian_master.onnx"),
                os.path.join(curr_dir, "..", "checkpoints", "lprnet_indian_master.onnx"),
                os.path.join(client_root, "training", "checkpoints", "lprnet_indian_master.onnx"),
                os.path.join(exe_dir, "checkpoints", "lprnet_indian_master.pth"),
                os.path.join(client_root, "checkpoints", "lprnet_indian_master.pth"),
                os.path.join(exe_dir, "checkpoints", "lprnet_best.pth"),
                os.path.join(client_root, "checkpoints", "lprnet_best.pth"),
                os.path.join(exe_dir, "checkpoints", "lprnet_indian.onnx"),
                os.path.join(client_root, "checkpoints", "lprnet_indian.onnx"),
                os.path.join(client_root, "checkpoints", "lprnet_indian_best.pth"),
            ]
            for c in candidates:
                if os.path.exists(c):
                    self.model_path = os.path.abspath(c)
                    self.use_onnx = c.endswith(".onnx")
                    break

        self._load_model()

    @property
    def is_loaded(self):
        return (self.session is not None) or (self.torch_model is not None)

    def _load_model(self):
        if self.model_path and self.model_path.endswith(".onnx"):
            try:
                import onnxruntime as ort
                opts = ort.SessionOptions()
                opts.intra_op_num_threads = 2
                opts.graph_optimization_level = ort.GraphOptimizationLevel.ORT_ENABLE_ALL
                self.session = ort.InferenceSession(self.model_path, opts, providers=["CPUExecutionProvider"])
                self.input_name = self.session.get_inputs()[0].name
                inp_shape = self.session.get_inputs()[0].shape
                if len(inp_shape) == 4:
                    if isinstance(inp_shape[2], int) and inp_shape[2] > 0:
                        self.input_height = inp_shape[2]
                    if isinstance(inp_shape[3], int) and inp_shape[3] > 0:
                        self.input_width = inp_shape[3]
                print(f"[LPRNetEngine] Successfully loaded ONNX model: {self.model_path} (Input: {self.input_width}x{self.input_height})")
                return
            except Exception as e:
                print(f"[LPRNetEngine] Failed to load ONNX: {e}, attempting PyTorch fallback...")
                if self.model_path:
                    pth_candidate = self.model_path.replace(".onnx", ".pth")
                    if os.path.exists(pth_candidate):
                        self.model_path = pth_candidate

        # PyTorch Model Loading (Auto Architecture Detection)
        if self.model_path and os.path.exists(self.model_path):
            try:
                state = torch.load(self.model_path, map_location="cpu", weights_only=False)
                if isinstance(state, dict) and "stn.0.weight" in state:
                    self.torch_model = MasterLPRNetSTN(num_classes=NUM_CLASSES)
                    self.torch_model.load_state_dict(state, strict=True)
                    print(f"[LPRNetEngine] Successfully loaded Legacy STN PyTorch model: {self.model_path} (~4.8MB)")
                else:
                    self.torch_model = MasterLPRNet1M(class_num=NUM_CLASSES)
                    self.torch_model.load_state_dict(state, strict=True)
                    print(f"[LPRNetEngine] Successfully loaded Master 1M PyTorch model: {self.model_path} (~870KB)")

                self.torch_model.eval()
                self.input_width = 94
                self.input_height = 24
            except Exception as e:
                print(f"[LPRNetEngine] PyTorch load error: {e}")

        if not self.is_loaded:
            raise RuntimeError(f"[LPRNetEngine] Fatal: Failed to load LPRNet model from '{self.model_path}'! Model weights must exist and be valid.")
        
        print(f"[LPRNetEngine] Model active: {self.model_path} (Format: {'ONNX Runtime' if self.session is not None else 'PyTorch'})")

    MEAN = np.array([0.485, 0.456, 0.406], dtype=np.float32).reshape(1, 1, 3)
    STD = np.array([0.229, 0.224, 0.225], dtype=np.float32).reshape(1, 1, 3)

    def preprocess(self, plate_bgr):
        """Preprocesses cropped plate BGR image matching training pipeline [1, 3, 24, 94]."""
        interp = cv2.INTER_CUBIC if (plate_bgr.shape[0] < self.input_height) else cv2.INTER_AREA
        resized = cv2.resize(plate_bgr, (self.input_width, self.input_height), interpolation=interp)
        rgb = cv2.cvtColor(resized, cv2.COLOR_BGR2RGB).astype(np.float32) / 255.0
        norm = (rgb - self.MEAN) / self.STD
        tensor = np.transpose(norm, (2, 0, 1))
        tensor = np.expand_dims(tensor, axis=0).astype(np.float32)
        return tensor

    def decode_logits(self, logits):
        """Greedy CTC decode logits [1, num_classes, T] to plate string and confidence."""
        e_x = np.exp(logits - np.max(logits, axis=1, keepdims=True))
        probs_sm = e_x / np.sum(e_x, axis=1, keepdims=True)

        preds = np.argmax(probs_sm, axis=1)[0]
        probs = np.max(probs_sm, axis=1)[0]

        blank_idx = NUM_CLASSES - 1
        chars = []
        confidences = []
        prev_c = -1

        for c, p in zip(preds, probs):
            if c != prev_c and c != blank_idx:
                chars.append(CHARS[c])
                confidences.append(float(p))
            prev_c = c

        plate_text = "".join(chars)
        avg_conf = float(np.mean(confidences)) if confidences else 0.0
        return plate_text, avg_conf

    def read_plate(self, plate_bgr):
        """
        Executes ultra-fast neural inference.
        Returns: (plate_text, confidence, elapsed_ms)
        """
        if plate_bgr is None or plate_bgr.size == 0:
            return "", 0.0, 0.0

        t0 = time.perf_counter()
        inp = self.preprocess(plate_bgr)

        if self.session is not None:
            outputs = self.session.run(None, {self.input_name: inp})
            logits = outputs[0]
        elif self.torch_model is not None:
            with torch.no_grad():
                tensor_torch = torch.from_numpy(inp)
                out = self.torch_model(tensor_torch)
                logits = out.cpu().numpy()
        else:
            return "", 0.0, 0.0

        plate_text, conf = self.decode_logits(logits)
        elapsed_ms = (time.perf_counter() - t0) * 1000.0
        return plate_text, conf, elapsed_ms

    predict = read_plate

LPRNetEngine = IndianLPRNetEngine
