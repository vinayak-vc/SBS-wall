# SBS 3D Stereo Unity Package

A comprehensive Unity package for implementing Side-by-Side (SBS) 3D stereo rendering with real-time calibration and interaction controls.

## Overview

This package provides a complete solution for creating 3D stereo experiences in Unity using the Side-by-Side (SBS) format. It includes camera rig management, stereo settings, display controls, UI interface, and keyboard interactions for real-time adjustment of stereo parameters.

## Features

- **3D Stereo Camera Rig**: Dual camera setup for left and right eye rendering
- **Real-time Stereo Calibration**: Adjust IPD, convergence, FOV, and depth scale
- **Display Management**: Side-by-side rendering with eye swapping and mirroring
- **Interactive Controls**: Keyboard shortcuts for quick parameter adjustments
- **UI Interface**: Slider-based controls for fine-tuning stereo settings
- **Calibration Overlay**: Visual aid for stereo alignment
- **Persistent Settings**: PlayerPrefs integration for saving user preferences

## Package Structure

```
Script/
├── DisplayManager.cs          # Manages stereo display rendering
├── InteractionManager.cs      # Handles keyboard input and interactions
├── ObjectCarrier.cs          # Singleton for component references
├── Sbs3DCameraRig.cs         # 3D stereo camera rig controller
├── StereoSettingsManager.cs  # Manages stereo parameters and constraints
├── StereoUIController.cs     # UI controls and event handling
├── SBS.asmdef               # Assembly definition
└── Editor/
    └── PlayModeChecker.cs    # Editor utility for play mode transitions
```

## Core Components

### 1. SbsCameraRig
The main stereo camera system that manages left and right eye cameras.

**Key Features:**
- Automatic camera setup and positioning
- IPD (Interpupillary Distance) control
- Convergence distance adjustment
- Toe-in angle calculation
- Field of view management

**Public Methods:**
- `Initialize(float initialIpd, float fov)` - Setup cameras with initial parameters
- `SetIpd(float newIpd)` - Adjust interpupillary distance
- `SetConvergence(float distance)` - Set convergence distance
- `SetFov(float fov)` - Change field of view
- `SetToeIn(bool active)` - Enable/disable toe-in effect
- `SetDepthScale(float scale)` - Adjust depth perception

### 2. DisplayManager
Handles the rendering and display of stereo content.

**Key Features:**
- RenderTexture management for left and right views
- Side-by-side display layout
- Eye swapping functionality
- Mirroring support
- Border/padding controls

**Public Properties:**
- `leftImage` / `rightImage` - RawImage components for display
- `swapEyes` - Toggle left/right eye swapping
- `mirror` - Enable horizontal mirroring
- `border` - Add padding between stereo views

**Public Methods:**
- `ToggleSideBySide(int force)` - Enable/disable SBS mode
- `ApplyDisplay()` - Apply current display settings

### 3. StereoSettingsManager
Manages stereo parameters with validation and constraints.

**Parameter Ranges:**
- **IPD**: 0.055f - 0.075f (default: 0.065f)
- **Convergence**: 1f - 110f (default: 3f)
- **FOV**: 40f - 100f (default: 60f)
- **Depth Scale**: 0.5f - 2f (default: 1f)

**Public Methods:**
- `UpdateValue()` - Apply current settings to camera rig

### 4. InteractionManager
Provides keyboard-based interaction controls.

**Default Key Bindings:**
- `T` - Toggle toe-in effect
- `F` - Cycle through FOV presets (60°, 75°, 90°)
- `M` - Swap left/right eyes
- `Tab` - Toggle calibration overlay
- `F5` - Toggle side-by-side mode

**Public Methods:**
- `SetFeatureEnabled(string feature, bool enabled)` - Enable/disable specific features
- `SetInteractionEnabled(bool active)` - Enable/disable all interactions

### 5. StereoUIController
Manages the UI interface for stereo parameter adjustment.

**UI Elements:**
- Sliders for IPD, convergence, FOV, depth scale, and border
- Toggles for toe-in and mirror effects
- Buttons for eye swapping, calibration, and reset

**Public Methods:**
- `ResetSlidersToDefaults()` - Reset all parameters to default values
- `ToggleCalibration()` - Show/hide calibration overlay

### 6. ObjectCarrier
Singleton pattern implementation for component reference management.

**Features:**
- Automatic component discovery
- Centralized access to all stereo components
- Prevents duplicate instances

## Setup Instructions

### 1. Basic Setup

1. **Create Camera Rig:**
   - Create an empty GameObject named "SBS Camera Rig"
   - Add the `SbsCameraRig` component
   - Assign your main camera to the `mainCamera` field

2. **Setup Display:**
   - Create a Canvas with two RawImage components for left and right views
   - Add the `DisplayManager` component to a GameObject
   - Assign the RawImage components to `leftImage` and `rightImage` fields

3. **Add UI Controls:**
   - Create UI sliders and toggles for stereo parameters
   - Add the `StereoUIController` component
   - Wire up all UI elements to their respective fields

4. **Setup Object Carrier:**
   - Create an empty GameObject named "Object Carrier"
   - Add the `ObjectCarrier` component
   - The component will automatically find and reference all other components

### 2. Layer Configuration

The DisplayManager automatically configures the main camera to render only the layer of the left image GameObject. Ensure your 3D content is on the same layer as the display images.

### 3. RenderTexture Setup

RenderTextures are automatically created and managed by the DisplayManager. They are sized to match the screen resolution and updated when the screen size changes.

## Usage Examples

### Programmatic Control

```csharp
// Access components through ObjectCarrier
var cameraRig = ObjectCarrier.Instance.sbsCameraRig;
var settings = ObjectCarrier.Instance.stereoSettingsManager;
var display = ObjectCarrier.Instance.displayManager;

// Adjust stereo parameters
settings.ipd = 0.070f;
settings.convergence = 5f;
settings.fov = 75f;
settings.UpdateValue();

// Toggle display modes
display.swapEyes = true;
display.mirror = true;
display.ApplyDisplay();

// Enable/disable SBS mode
display.ToggleSideBySide(1); // Enable
display.ToggleSideBySide(0); // Disable
```

### Custom Key Bindings

```csharp
var interaction = ObjectCarrier.Instance.interactionManager;

// Customize key bindings
interaction.toggleToeInKey = KeyCode.Y;
interaction.cycleFovKey = KeyCode.G;
interaction.swapEyesKey = KeyCode.X;

// Enable/disable specific features
interaction.SetFeatureEnabled("toeintoggle", false);
interaction.SetFeatureEnabled("fovcycle", true);
```

### UI Integration

```csharp
var uiController = ObjectCarrier.Instance.stereoUIController;

// Reset to default values
uiController.ResetSlidersToDefaults();

// Toggle calibration overlay
uiController.ToggleCalibration();
```

## Best Practices

### 1. Performance Optimization
- Use appropriate layer masks to limit rendering
- Consider using lower resolution RenderTextures for mobile platforms
- Implement object pooling for dynamic content

### 2. User Experience
- Provide visual feedback for parameter changes
- Include calibration guides for optimal stereo viewing
- Save user preferences for consistent experience

### 3. Content Guidelines
- Maintain proper stereo depth ranges (avoid extreme parallax)
- Test on target display devices
- Consider comfort guidelines for extended viewing

## Troubleshooting

### Common Issues

1. **No Stereo Effect Visible:**
   - Ensure SBS mode is enabled (`ToggleSideBySide(1)`)
   - Check that both left and right images are active
   - Verify camera rig is properly configured

2. **Incorrect Stereo Alignment:**
   - Adjust IPD to match viewer's interpupillary distance
   - Fine-tune convergence distance for comfortable viewing
   - Use calibration overlay for precise alignment

3. **Performance Issues:**
   - Reduce RenderTexture resolution
   - Optimize scene geometry and materials
   - Check layer masks to limit unnecessary rendering

### Debug Information

The package includes comprehensive debug logging. Check the Unity Console for:
- Camera setup confirmation
- Parameter change notifications
- Error messages for missing components

## Dependencies

- **Unity Version**: 2020.3 LTS or later
- **TextMeshPro**: Required for UI text elements
- **UI Toolkit**: For slider and toggle components

## License

This package is provided as-is for educational and commercial use. Please refer to your project's licensing requirements.

## Support

For technical support or feature requests, please refer to the project documentation or contact the development team.

---

**Note**: This package is designed for Unity's built-in render pipeline. For URP or HDRP compatibility, additional shader modifications may be required.
