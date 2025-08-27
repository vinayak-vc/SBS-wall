using System;

using UnityEngine;

using ViitorCloud.SBS;
public class ObjectCarrier : MonoBehaviour {
    public SbsCameraRig sbsCameraRig;
    public StereoSettingsManager stereoSettingsManager;
    public DisplayManager displayManager;
    public StereoUIController stereoUIController;
    public InteractionManager interactionManager;


    public static ObjectCarrier Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(gameObject);
        }

        if (!sbsCameraRig) {
            sbsCameraRig = FindObjectOfType<SbsCameraRig>();
        }

        if (!stereoSettingsManager) {
            stereoSettingsManager = FindObjectOfType<StereoSettingsManager>();
        }

        if (!displayManager) {
            displayManager = FindObjectOfType<DisplayManager>();
        }

        if (!stereoUIController) {
            stereoUIController = FindObjectOfType<StereoUIController>();
        }

        if (!interactionManager) {
            interactionManager = FindObjectOfType<InteractionManager>();
        }
    }

  
}