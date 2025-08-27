#if UNITY_EDITOR
using UnityEditor;

using UnityEngine;

namespace ViitorCloud.SBS.Editor {
    [InitializeOnLoad]
    public class PlayModeChecker {

        private static DisplayManager _displayManager;
        static PlayModeChecker() {
            // Listen for play mode state changes
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state) {
            if (EditorApplication.isPlaying == false) {
                if (_displayManager == null) {
                    _displayManager = Object.FindObjectOfType<DisplayManager>();
                }

                if (_displayManager) {
                    RectTransform leftRtf = _displayManager.leftImage.GetComponent<RectTransform>();
                    leftRtf.anchorMin = new Vector2(0, 0);
                    leftRtf.anchorMax = new Vector2(1, 1);
                    leftRtf.offsetMin = Vector2.zero;
                    leftRtf.offsetMax = Vector2.zero;
                    _displayManager.rightImage.enabled = false;
                } else {
                    Debug.LogError("DisplayManager not found");
                }
            }
        }
    }
}
#endif