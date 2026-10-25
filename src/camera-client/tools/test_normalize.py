#!/usr/bin/env python3
"""
Unit test suite for MoRTH Indian license plate normalizer.
Tests 30+ real Indian plate formats across DL 1-digit RTO, DL 2-digit RTO,
other states, BH series, series lengths 0-3, and positional error corrections.
"""

import sys
import os
import re

# Add parent directory to path so core.anpr_engine can be imported
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from core.anpr_engine import IndianAnprEngine

# 30+ Real Indian Plate Test Cases (already valid - MUST NOT BE CHANGED)
VALID_PLATES = [
    # 1. Delhi (DL) 1-digit RTO (series 1-3 letters)
    "DL3CAY3120",
    "DL9CAY3140",
    "DL1C1234",
    "DL4CA1234",
    "DL8C1111",
    "DL2AB9999",

    # 2. Delhi (DL) 2-digit RTO
    "DL09CA3140",
    "DL12CD5678",
    "DL01A1234",
    "DL10BB1001",

    # 3. Other Indian States (2-digit RTO, series 0-3 letters)
    "MH12DE1431",   # Maharashtra (Pune)
    "MH02CB1999",   # Maharashtra (Mumbai West)
    "MH03CG0018",   # Maharashtra (Mumbai East)
    "UP32AB1234",   # Uttar Pradesh (Lucknow)
    "UP16AZ9999",   # Uttar Pradesh (Noida)
    "UP14DK8888",   # Uttar Pradesh (Ghaziabad)
    "HR26DK8332",   # Haryana (Gurgaon)
    "HR51BM4321",   # Haryana (Faridabad)
    "KA01MJ5005",   # Karnataka (Bangalore Central)
    "KA05NB1234",   # Karnataka (Bangalore South)
    "GJ01AB1234",   # Gujarat (Ahmedabad)
    "GJ06CD5678",   # Gujarat (Vadodara)
    "TN09BK4321",   # Tamil Nadu (Chennai)
    "TN22CZ8888",   # Tamil Nadu (Meenambakkam)
    "RJ14CV0002",   # Rajasthan (Jaipur)
    "PB08CD5555",   # Punjab (Jalandhar)
    "WB02AK9999",   # West Bengal (Kolkata)
    "KL07BN1234",   # Kerala (Ernakulam)
    "TS09FA5678",   # Telangana (Hyderabad)
    "AP09AB1234",   # Andhra Pradesh

    # 4. Series length 0 (vintage / old registrations)
    "HR261234",
    "DL11234",
    "MH011234",

    # 5. Bharat (BH) Series
    "22BH1234AA",
    "21BH9999B",
    "23BH0001AZ",
]

# Plates with common OCR confusions that SHOULD be normalized
CORRECTABLE_PLATES = [
    # State code fixes
    ("0L9CAY3140", "DL9CAY3140"),   # 0L -> DL
    ("OL3CAY3120", "DL3CAY3120"),   # OL -> DL
    ("M812DE1431", "MH12DE1431"),   # M8 -> MH
    ("H826DK8332", "HR26DK8332"),   # H8 -> HR
    ("U832AB1234", "UP32AB1234"),   # U8 -> UP
    ("U916AZ9999", "UP16AZ9999"),   # U9 -> UP
    ("B801AB1234", "BR01AB1234"),   # B8 -> BR
    ("W802AK9999", "WB02AK9999"),   # W8 -> WB

    # Positional fixes (letters to digits in number section)
    ("MH12DE143I", "MH12DE1431"),   # I -> 1 in digit pos
    ("DL9CAY314O", "DL9CAY3140"),   # O -> 0 in digit pos
    ("UP32ABS234", "UP32AB5234"),   # S -> 5 in digit pos
    ("HR26DK833Z", "HR26DK8332"),   # Z -> 2 in digit pos
    ("GJ01AB12B4", "GJ01AB1284"),   # B -> 8 in digit pos
    ("RJ14CV000G", "RJ14CV0006"),   # G -> 6 in digit pos

    # Watermark removal
    ("INDDL9CAY3140", "DL9CAY3140"),
    ("INDIAMH12DE1431", "MH12DE1431"),
]

def run_tests():
    print("=" * 65)
    print("  🧪 RUNNING INDIAN PLATE NORMALIZER VERIFICATION SUITE")
    print("=" * 65)

    passed = 0
    failed = 0

    print("\n--- Part 1: Valid Plates Must NOT Change ---")
    for plate in VALID_PLATES:
        result = IndianAnprEngine.normalize_indian_plate(plate)
        if result == plate:
            passed += 1
            print(f"  [PASS] '{plate}' -> '{result}'")
        else:
            failed += 1
            print(f"  [FAIL] '{plate}' -> '{result}' (Expected: '{plate}')")

    print(f"\nPart 1 Result: {passed}/{len(VALID_PLATES)} passed")

    print("\n--- Part 2: Correctable Plates Must Be Fixed ---")
    part2_passed = 0
    for raw, expected in CORRECTABLE_PLATES:
        result = IndianAnprEngine.normalize_indian_plate(raw)
        if result == expected:
            part2_passed += 1
            print(f"  [PASS] '{raw}' -> '{result}'")
        else:
            failed += 1
            print(f"  [FAIL] '{raw}' -> '{result}' (Expected: '{expected}')")

    print(f"\nPart 2 Result: {part2_passed}/{len(CORRECTABLE_PLATES)} passed")
    total_passed = passed + part2_passed
    total_tests = len(VALID_PLATES) + len(CORRECTABLE_PLATES)
    print("=" * 65)
    print(f"Final Test Result: {total_passed}/{total_tests} tests passed")
    print("=" * 65)
    return failed == 0

if __name__ == "__main__":
    success = run_tests()
    sys.exit(0 if success else 1)
