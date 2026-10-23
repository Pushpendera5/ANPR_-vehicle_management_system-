import requests
import json
import time

class BackendClient:
    def __init__(self, base_url="http://localhost:5055"):
        self.base_url = base_url.rstrip("/")
        self.session = requests.Session()

    def send_anpr_event(self, plate_number, camera_ip, direction="IN", confidence=0.95, plate_image_url=None):
        """
        Sends detected plate to backend API /api/v1/integration/anpr-events.
        Returns: (success: bool, decision: str, reason: str, trigger_barrier: bool)
        """
        url = f"{self.base_url}/api/v1/integration/anpr-events"
        payload = {
            "PlateNumber": plate_number,
            "CameraIp": camera_ip,
            "Direction": direction,
            "Confidence": confidence,
            "IsSimulated": False,
            "PlateImageUrl": plate_image_url
        }

        try:
            resp = self.session.post(url, json=payload, timeout=2.5)
            if resp.status_code == 200:
                data = resp.json()
                if data.get("success", False) or data.get("isSuccess", False):
                    result_data = data.get("data", {})
                    decision = result_data.get("decision", "Authorized")
                    reason = result_data.get("reason", "Plate verified")
                    trigger_barrier = result_data.get("triggerBarrier", False)
                    return True, decision, reason, trigger_barrier, result_data
                else:
                    return False, "Denied", data.get("message", "Validation failed"), False, {}
            else:
                return False, "Error", f"HTTP {resp.status_code}", False, {}
        except Exception as ex:
            return False, "Offline", str(ex), False, {}
