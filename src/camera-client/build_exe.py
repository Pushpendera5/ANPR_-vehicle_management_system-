import os
import sys
import subprocess

import shutil

def build():
    script_dir = os.path.dirname(os.path.abspath(__file__))
    os.chdir(script_dir)

    print("==================================================")
    print("  [*] CLEANING CACHES & BUILDING GateCameraClient.exe")
    print("==================================================")

    # 1. Clear old build artifacts & caches
    build_dir = os.path.join(script_dir, "build")
    build_dist = os.path.join(script_dir, "dist", "GateCameraClient_Build")
    for d in [build_dir, build_dist]:
        if os.path.exists(d):
            print(f"[*] Removing cache directory: {d}")
            try:
                shutil.rmtree(d, ignore_errors=True)
            except Exception as e:
                print(f"Warning cleaning {d}: {e}")

    # Remove all __pycache__ folders
    for root, dirs, files in os.walk(script_dir):
        if "__pycache__" in dirs:
            pycache_path = os.path.join(root, "__pycache__")
            try:
                shutil.rmtree(pycache_path, ignore_errors=True)
            except Exception:
                pass

    print("[*] All caches cleared successfully!")

    cmd = [
        sys.executable,
        "-m", "PyInstaller",
        "--noconfirm",
        "--clean",
        "GateCameraClient.spec"
    ]

    print(f"Running command: {' '.join(cmd)}")
    res = subprocess.run(cmd)

    if res.returncode == 0:
        target_dir = os.path.join(script_dir, "dist", "GateCameraClient")
        
        print("\nSyncing compiled files into target distribution folder...")
        subprocess.run(["robocopy", build_dist, target_dir, "/E", "/IS", "/IT", "/NFL", "/NDL", "/NJH", "/NJS"], shell=True)
        
        # Ensure latest models and checkpoints are in dist
        models_src = os.path.join(script_dir, "models")
        models_dst = os.path.join(target_dir, "models")
        checkpoints_src = os.path.join(script_dir, "checkpoints")
        checkpoints_dst = os.path.join(target_dir, "checkpoints")
        
        if os.path.exists(models_src):
            subprocess.run(["robocopy", models_src, models_dst, "/E", "/NFL", "/NDL", "/NJH", "/NJS"], shell=True)
        if os.path.exists(checkpoints_src):
            subprocess.run(["robocopy", checkpoints_src, checkpoints_dst, "/E", "/NFL", "/NDL", "/NJH", "/NJS"], shell=True)
        
        exe_path = os.path.join(target_dir, "GateCameraClient.exe")
        print("\n==================================================")
        print("  [OK] FRESH BUILD SUCCESSFUL!")
        print(f"  EXE created at: {exe_path}")
        print("==================================================")
    else:
        print("\nBuild failed with code:", res.returncode)

if __name__ == "__main__":
    build()
