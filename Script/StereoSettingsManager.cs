using UnityEngine;
namespace ViitorCloud.SBS {
    public class StereoSettingsManager : MonoBehaviour {

        public const float IPD_MIN = 0.055f;
        public const float IPD_MAX = 0.075f;
        public const float IPD_DEFAULT = 0.065f;

        public const float Convergence_MIN = 1f;
        public const float Convergence_MAX = 110f;
        public const float Convergence_DEFAULT = 3f;

        public const float FOV_MIN = 40f;
        public const float FOV_MAX = 100f;
        public const float FOV_DEFAULT = 60f;

        public const float Depth_MIN = 0.5f;
        public const float Depth_MAX = 2f;
        public const float Depth_DEFAULT = 1f;

        [Range(IPD_MIN, IPD_MAX)] public float ipd = IPD_DEFAULT;
        [Range(Convergence_MIN, Convergence_MAX)]
        public float convergence = Convergence_DEFAULT;
        [Range(FOV_MIN, FOV_MAX)] public float fov = FOV_DEFAULT;
        [Range(Depth_MIN, Depth_MAX)] public float depthScale = Depth_DEFAULT;
        public bool toeInEnabled = false;
        private SbsCameraRig _sbsCameraRig;

        private void Start() {
            _sbsCameraRig = ObjectCarrier.Instance.sbsCameraRig;
            _sbsCameraRig.Initialize(ipd, fov);
        }

        public void UpdateValue() {
            _sbsCameraRig.SetIpd(ipd);
            _sbsCameraRig.SetConvergence(convergence);
            _sbsCameraRig.SetFov(fov);
            _sbsCameraRig.SetDepthScale(depthScale);
            _sbsCameraRig.SetToeIn(toeInEnabled);
        }
    }
}