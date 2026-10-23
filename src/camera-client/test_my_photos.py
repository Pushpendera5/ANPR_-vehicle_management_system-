import cv2
import sys
import os

# Ensure local camera-client path is in sys.path
BASE_DIR = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, BASE_DIR)

from core.anpr_engine import IndianAnprEngine

print("="*65)
print("  🚀 INDIAN ANPR ENGINE - REAL-TIME SOFTWARE VERIFICATION")
print("="*65)

engine = IndianAnprEngine()

# Paths to the uploaded images
uploaded_images = [
    ("Photo 1: Yellow Commercial Plate", r"C:\Users\hp\.gemini\antigravity-ide\brain\6b04bf8a-cbeb-44f4-9b71-8e454ee3eef4\.user_uploaded\media_1792403434003.jpg"),
    ("Photo 2: White Private Car Plate", r"C:\Users\hp\.gemini\antigravity-ide\brain\6b04bf8a-cbeb-44f4-9b71-8e454ee3eef4\.user_uploaded\media_1792403434007.jpg")
]

for title, img_path in uploaded_images:
    print("\n" + "-"*65)
    print(f"▶ {title}")
    print(f"  File Path: {img_path}")
    
    if not os.path.exists(img_path):
        print("  ❌ File not found!")
        continue
        
    frame = cv2.imread(img_path)
    h, w = frame.shape[:2]
    print(f"  Resolution: {w}x{h} px")
    
    # Step 1: YOLO Detection
    detections = engine.track_plates(frame)
    print(f"  YOLO Detections: {len(detections)} plate(s) found")
    
    if detections:
        box = detections[0]["box_small"]
        yolo_conf = detections[0]["conf"]
        x1, y1, x2, y2 = box
        print(f"  Plate Bounding Box: [X1={x1}, Y1={y1}, X2={x2}, Y2={y2}] (Conf: {yolo_conf:.2f})")
        
        plate_crop = frame[y1:y2, x1:x2]
        plate_text, ocr_conf = engine.extract_plate_number(plate_crop)
        if not plate_text:
            # Fallback to direct frame for tightly cropped photo uploads
            plate_text, ocr_conf = engine.extract_plate_number(frame)
            
        print("\n  🎯 SOFTWARE OUTPUT:")
        print(f"     ► DETECTED NUMBER: {plate_text}")
        print(f"     ► CONFIDENCE     : {ocr_conf * 100:.1f} %")
    else:
        plate_text, ocr_conf = engine.extract_plate_number(frame)
        print("\n  🎯 SOFTWARE OUTPUT (Direct Crop):")
        print(f"     ► DETECTED NUMBER: {plate_text}")
        print(f"     ► CONFIDENCE     : {ocr_conf * 100:.1f} %")

print("\n" + "="*65)
print("  ✅ VERIFICATION COMPLETE")
print("="*65)
