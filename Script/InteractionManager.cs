using System;

using UnityEngine;

namespace ViitorCloud.SBS {
    public class InteractionManager : MonoBehaviour {
        [Header("Global Enable")]
        public bool interactionEnabled = true;

        [Header("Key Bindings")]
        public KeyCode toggleToeInKey = KeyCode.T;
        public KeyCode cycleFovKey = KeyCode.F;
        public KeyCode swapEyesKey = KeyCode.M;
        public KeyCode toggleCalibrationKey = KeyCode.Tab;
        public KeyCode toggleSideBySideKey = KeyCode.F5;

        [Header("Feature Enable Flags")]
        public bool enableToeInToggle = true;
        public bool enableFovCycle = true;
        public bool enableSwapEyes = true;
        public bool enableCalibrationToggle = true;
        public bool enableSideBySideToggle = true;

        private readonly float[] _fovPresets = {
            60f, 75f, 90f
        };
        private int _fovIndex;

        private StereoSettingsManager _stereoSettingsManager;
        private DisplayManager _displayManager;

        private void Start() {
            _stereoSettingsManager = ObjectCarrier.Instance.stereoSettingsManager;
            _displayManager = ObjectCarrier.Instance.displayManager;

            SetInteractionEnabled(PlayerPrefs.GetInt(nameof(interactionEnabled), 1) == 1);
        }

        private void Update() {
            if (!interactionEnabled) return;

            if (enableToeInToggle && Input.GetKeyDown(toggleToeInKey))
                ToggleToeIn();

            if (enableFovCycle && Input.GetKeyDown(cycleFovKey))
                CycleFov();

            if (enableSwapEyes && Input.GetKeyDown(swapEyesKey))
                SwapEyes();

            if (enableCalibrationToggle && Input.GetKeyDown(toggleCalibrationKey))
                ToggleCalibration();

            if (enableSideBySideToggle && Input.GetKeyDown(toggleSideBySideKey))
                ToggleSideBySide();
        }

        // Modular Methods
        public void ToggleToeIn() {
            _stereoSettingsManager.toeInEnabled = !_stereoSettingsManager.toeInEnabled;
            _stereoSettingsManager.UpdateValue();
        }

        public void CycleFov() {
            _fovIndex = (_fovIndex + 1) % _fovPresets.Length;
            _stereoSettingsManager.fov = _fovPresets[_fovIndex];
            _stereoSettingsManager.UpdateValue();
        }

        public void SwapEyes() {
            _displayManager.swapEyes = !_displayManager.swapEyes;
            _displayManager.ApplyDisplay();
        }

        public void ToggleCalibration() {
            ObjectCarrier.Instance.stereoUIController.ToggleCalibration();
        }

        public void ToggleSideBySide() {
            _displayManager.ToggleSideBySide(-1);
        }

        public void SetFeatureEnabled(string feature, bool enabled) {
            switch (feature.ToLower()) {
                case "toeintoggle": enableToeInToggle = enabled; break;
                case "fovcycle": enableFovCycle = enabled; break;
                case "swapeyes": enableSwapEyes = enabled; break;
                case "calibrationtoggle": enableCalibrationToggle = enabled; break;
                case "sidebysidetoggle": enableSideBySideToggle = enabled; break;
                default: Debug.LogWarning("Feature not found: " + feature); break;
            }
        }

        public void SetInteractionEnabled(bool active) {
            interactionEnabled = active;
            PlayerPrefs.SetInt(nameof(interactionEnabled), active ? 1 : 0);
        }
    }
}