using UnityEngine;
namespace ViitorCloud.SBS {
    public class SbsCameraRig : MonoBehaviour {
        
        public bool isSbsEnabled = true;
        
        [Header("Cameras")]
        public Camera mainCamera;
        public Camera leftCamera;
        public Camera rightCamera;

        private float _ipd = 0.065f;
        private float _convergenceDistance = 3f;
        private float _depthScale = 1f;
        private bool _toeInEnabled;

        public void Initialize(float initialIpd, float fov) {
            _ipd = initialIpd;
            SetupCameras(fov);
        }

        public void ToggleSideBySideMode(bool toggle) {
            ObjectCarrier.Instance.displayManager.ToggleSideBySide(toggle ? 1 : 0);
        }

        private void SetupCameras(float fov) {
            if (!leftCamera) {
                GameObject left = new GameObject("LeftCamera");
                left.transform.SetParent(transform);
                leftCamera = left.AddComponent<Camera>();
            }
            if (!rightCamera) {
                GameObject right = new GameObject("RightCamera");
                right.transform.SetParent(transform);
                rightCamera = right.AddComponent<Camera>();
            }

            leftCamera.fieldOfView = fov;
            rightCamera.fieldOfView = fov;

            ApplyStereoSettings();
        }

        public void SetIpd(float newIpd) {
            _ipd = newIpd * _depthScale;
            ApplyStereoSettings();
        }

        public void SetConvergence(float distance) {
            _convergenceDistance = distance;
            ApplyStereoSettings();
        }

        public void SetFov(float fov) {
            leftCamera.fieldOfView = fov;
            rightCamera.fieldOfView = fov;
            ApplyStereoSettings();
        }

        public void SetToeIn(bool active) {
            _toeInEnabled = active;
            ApplyStereoSettings();
        }

        public void SetDepthScale(float scale) {
            _depthScale = scale;
            ApplyStereoSettings();
        }

        public void ApplyStereoSettings() {
            float actualIpd = _ipd * _depthScale;

            leftCamera.transform.localPosition = new Vector3(-actualIpd / 2f, 0, 0);
            rightCamera.transform.localPosition = new Vector3(actualIpd / 2f, 0, 0);

            if (_toeInEnabled) {
                float angle = Mathf.Atan(_ipd / (2f * _convergenceDistance)) * Mathf.Rad2Deg;
                leftCamera.transform.localRotation = Quaternion.Euler(0, angle, 0);
                rightCamera.transform.localRotation = Quaternion.Euler(0, -angle, 0);
            } else {
                leftCamera.transform.localRotation = Quaternion.identity;
                rightCamera.transform.localRotation = Quaternion.identity;
            }
        }
    }
}