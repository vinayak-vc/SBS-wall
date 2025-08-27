using UnityEngine;
using UnityEngine.UI;
namespace ViitorCloud.SBS {
    public class DisplayManager : MonoBehaviour {
        public RawImage leftImage;
        public RawImage rightImage;
        public bool swapEyes = false;
        public bool mirror = false;
        public float border = 0f;

        [SerializeField] private RenderTexture leftRT;
        [SerializeField] private RenderTexture rightRT;

        private SbsCameraRig _sbsCameraRig;
        private void Start() {
            SetCameraToTargetLayerOnly();
            CreateRenderTextures();
            ToggleSideBySide(!_sbsCameraRig.isSbsEnabled ? 0 : PlayerPrefs.GetInt(nameof(_sbsCameraRig.isSbsEnabled)));
        }

        private void SetCameraToTargetLayerOnly() {
            _sbsCameraRig = ObjectCarrier.Instance.sbsCameraRig;
            if (_sbsCameraRig.mainCamera == null) _sbsCameraRig.mainCamera = Camera.main;
            if (_sbsCameraRig.mainCamera == null || leftImage == null || rightImage == null) {
                Debug.LogError("Main Camera or Target GameObject not assigned!");
                return;
            }

            // Get the target layer
            int targetLayer = leftImage.gameObject.layer;

            // Create mask only for that layer
            _sbsCameraRig.mainCamera.cullingMask = 1 << targetLayer;

            Debug.Log($"Camera now rendering only layer: {LayerMask.LayerToName(targetLayer)}");
        }

        private void CreateRenderTextures() {
            int renderTextureWidth = Screen.width;
            int renderTextureHeight = Screen.height;

            // Set RenderTextures
            if (!leftRT) {
                leftRT = new RenderTexture(renderTextureWidth, renderTextureHeight, 32, RenderTextureFormat.ARGB32);
            } else {
                if (leftRT.width != renderTextureWidth || leftRT.height != renderTextureHeight) {
                    leftRT.width = renderTextureWidth;
                    leftRT.height = renderTextureHeight;
                }
            }
            if (!rightRT) {
                rightRT = new RenderTexture(renderTextureWidth, renderTextureHeight, 32, RenderTextureFormat.ARGB32);
            } else {
                if (rightRT.width != renderTextureWidth || rightRT.height != renderTextureHeight) {
                    rightRT.width = renderTextureWidth;
                    rightRT.height = renderTextureHeight;
                }
            }

            leftRT.enableRandomWrite = true;
            rightRT.enableRandomWrite = true;

            _sbsCameraRig.leftCamera.targetTexture = leftRT;
            _sbsCameraRig.rightCamera.targetTexture = rightRT;

            leftImage.texture = leftRT;
            rightImage.texture = rightRT;

            leftImage.enabled = true;
            rightImage.enabled = true;

            RectTransform leftRtf = leftImage.GetComponent<RectTransform>();
            leftRtf.anchorMin = new Vector2(0, 0);
            leftRtf.anchorMax = new Vector2(0.5f, 1);
            leftRtf.offsetMin = Vector2.zero;
            leftRtf.offsetMax = Vector2.zero;

            RectTransform rightRtf = rightImage.GetComponent<RectTransform>();
            rightRtf.anchorMin = new Vector2(0.5f, 0);
            rightRtf.anchorMax = new Vector2(1, 1);
            rightRtf.offsetMin = Vector2.zero;
            rightRtf.offsetMax = Vector2.zero;
        }

        public void ToggleSideBySide(int force) {
            if (force == 0) {
                _sbsCameraRig.isSbsEnabled = false;
            } else if (force == 1) {
                _sbsCameraRig.isSbsEnabled = true;
            } else {
                _sbsCameraRig.isSbsEnabled = !_sbsCameraRig.isSbsEnabled;
            }
            if (!_sbsCameraRig.isSbsEnabled) {
                _sbsCameraRig.mainCamera.enabled = false;
                _sbsCameraRig.rightCamera.enabled = false;
                _sbsCameraRig.leftCamera.enabled = true;

                _sbsCameraRig.leftCamera.transform.localPosition = Vector3.zero;
                _sbsCameraRig.leftCamera.transform.localRotation = Quaternion.identity;
                _sbsCameraRig.leftCamera.transform.localScale = Vector3.one;
                _sbsCameraRig.leftCamera.targetTexture = null;

                leftImage.gameObject.SetActive(false);
                rightImage.gameObject.SetActive(false);
            } else {
                _sbsCameraRig.mainCamera.enabled = true;
                _sbsCameraRig.rightCamera.enabled = true;
                _sbsCameraRig.leftCamera.enabled = true;

                _sbsCameraRig.leftCamera.targetTexture = leftRT;

                leftImage.gameObject.SetActive(true);
                rightImage.gameObject.SetActive(true);
                _sbsCameraRig.ApplyStereoSettings();
            }
            PlayerPrefs.SetInt(nameof(_sbsCameraRig.isSbsEnabled), _sbsCameraRig.isSbsEnabled ? 1 : 0);
        }

        public void ApplyDisplay() {
            if (swapEyes) {
                leftImage.texture = rightRT;
                rightImage.texture = leftRT;
            } else {
                leftImage.texture = leftRT;
                rightImage.texture = rightRT;
            }

            // Mirror
            leftImage.rectTransform.localScale = mirror ? new Vector3(-1, 1, 1) : Vector3.one;
            rightImage.rectTransform.localScale = mirror ? new Vector3(-1, 1, 1) : Vector3.one;

            // Borders (padding)
            leftImage.rectTransform.offsetMax = new Vector2(-border, 0);
            rightImage.rectTransform.offsetMin = new Vector2(border, 0);
        }
    }
}