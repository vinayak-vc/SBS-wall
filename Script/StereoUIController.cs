using TMPro;

using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
namespace ViitorCloud.SBS {
    public class StereoUIController : MonoBehaviour {
        [Header("UI Elements")]
        public Slider ipdSlider;
        public Slider convergenceSlider;
        public Slider fovSlider;
        public Slider depthSlider;
        public Slider borderSlider;

        public TextMeshProUGUI ipdSliderValue;
        public TextMeshProUGUI convergenceSliderValue;
        public TextMeshProUGUI fovSliderValue;
        public TextMeshProUGUI depthSliderValue;
        public TextMeshProUGUI borderSliderValue;

        public Toggle toeInToggle;
        public Toggle mirrorToggle;

        public Button swapEyesButton;
        public Button calibrationButton;
        public Button resetButton;

        [Header("Slider Limits & Defaults")]
        public float borderMin = 0f;
        public float borderMax = 0.2f;

        public GameObject calibrationOverlay;

        private StereoSettingsManager _stereoSettingsManager;
        private DisplayManager _displayManager;

        private void Start() {
            _stereoSettingsManager = ObjectCarrier.Instance.stereoSettingsManager;
            _displayManager = ObjectCarrier.Instance.displayManager;

            borderSlider.minValue = borderMin;
            borderSlider.maxValue = borderMax;
        }

        private void OnEnable() {
            // Hook up listeners
            ipdSlider.onValueChanged.AddListener(IpdSliderValueChange);
            convergenceSlider.onValueChanged.AddListener(ConvergenceSliderValueChange);
            fovSlider.onValueChanged.AddListener(FovSliderValueChange);
            depthSlider.onValueChanged.AddListener(DepthSliderValueChange);
            borderSlider.onValueChanged.AddListener(BorderSliderValueChange);

            toeInToggle.onValueChanged.AddListener(ToeInToggleValueChange);
            mirrorToggle.onValueChanged.AddListener(MirrorToggleValueChange);

            swapEyesButton.onClick.AddListener(SwapEyesButtonValueChange);
            calibrationButton.onClick.AddListener(ToggleCalibration);
            resetButton.onClick.AddListener(ResetSlidersToDefaults);
        }

        private void OnDisable() {
            ipdSlider.onValueChanged.RemoveListener(IpdSliderValueChange);
            convergenceSlider.onValueChanged.RemoveListener(ConvergenceSliderValueChange);
            fovSlider.onValueChanged.RemoveListener(FovSliderValueChange);
            depthSlider.onValueChanged.RemoveListener(DepthSliderValueChange);
            borderSlider.onValueChanged.RemoveListener(BorderSliderValueChange);

            toeInToggle.onValueChanged.RemoveListener(ToeInToggleValueChange);
            mirrorToggle.onValueChanged.RemoveListener(MirrorToggleValueChange);

            swapEyesButton.onClick.RemoveListener(SwapEyesButtonValueChange);
            calibrationButton.onClick.RemoveListener(ToggleCalibration);
            resetButton.onClick.RemoveListener(ResetSlidersToDefaults);
        }

        [ContextMenu("Reset Sliders To Defaults")]
        public void ResetSlidersToDefaults() {

            // Apply slider ranges
            ipdSlider.minValue = StereoSettingsManager.IPD_MIN;
            ipdSlider.maxValue = StereoSettingsManager.IPD_MAX;

            convergenceSlider.minValue = StereoSettingsManager.Convergence_MIN;
            convergenceSlider.maxValue = StereoSettingsManager.Convergence_MAX;

            fovSlider.minValue = StereoSettingsManager.FOV_MIN;
            fovSlider.maxValue = StereoSettingsManager.FOV_MAX;

            depthSlider.minValue = StereoSettingsManager.Depth_MIN;
            depthSlider.maxValue = StereoSettingsManager.Depth_MAX;

            borderSlider.minValue = borderMin;
            borderSlider.maxValue = borderMax;

            _displayManager.swapEyes = false;
            _displayManager.mirror = false;

            // Init sliders with current values
            ipdSlider.SetValueWithoutNotify(StereoSettingsManager.IPD_DEFAULT);
            convergenceSlider.SetValueWithoutNotify(StereoSettingsManager.Convergence_DEFAULT);
            fovSlider.SetValueWithoutNotify(StereoSettingsManager.FOV_DEFAULT);
            depthSlider.SetValueWithoutNotify(StereoSettingsManager.Depth_DEFAULT);
            borderSlider.SetValueWithoutNotify(0);

            toeInToggle.SetIsOnWithoutNotify(false);
            mirrorToggle.SetIsOnWithoutNotify(false);

            ToeInToggleValueChange(toeInToggle.isOn);
            MirrorToggleValueChange(mirrorToggle.isOn);

            IpdSliderValueChange(ipdSlider.value);
            ConvergenceSliderValueChange(convergenceSlider.value);
            FovSliderValueChange(fovSlider.value);
            DepthSliderValueChange(depthSlider.value);
            BorderSliderValueChange(borderSlider.value);
        }

        private void SwapEyesButtonValueChange() {
            _displayManager.swapEyes = !_displayManager.swapEyes;
            _displayManager.ApplyDisplay();
        }
        private void MirrorToggleValueChange(bool v) {
            _displayManager.mirror = v;
            _displayManager.ApplyDisplay();
        }
        private void ToeInToggleValueChange(bool v) {
            _stereoSettingsManager.toeInEnabled = v;
            _stereoSettingsManager.UpdateValue();
        }
        private void BorderSliderValueChange(float v) {
            _displayManager.border = v;
            borderSliderValue.text = v.ToString("F3");
            _displayManager.ApplyDisplay();
        }
        private void DepthSliderValueChange(float v) {
            _stereoSettingsManager.depthScale = v;
            depthSliderValue.text = v.ToString("F2");
            _stereoSettingsManager.UpdateValue();
        }
        private void FovSliderValueChange(float v) {
            _stereoSettingsManager.fov = v;
            fovSliderValue.text = v.ToString("F0");
            _stereoSettingsManager.UpdateValue();
        }
        private void ConvergenceSliderValueChange(float v) {

            _stereoSettingsManager.convergence = v;
            convergenceSliderValue.text = v.ToString("F2");
            _stereoSettingsManager.UpdateValue();
        }
        private void IpdSliderValueChange(float v) {
            _stereoSettingsManager.ipd = v;
            ipdSliderValue.text = v.ToString("F3");
            _stereoSettingsManager.UpdateValue();
        }

        public void ToggleCalibration() {
            calibrationOverlay.SetActive(!calibrationOverlay.activeInHierarchy);
        }
    }
}