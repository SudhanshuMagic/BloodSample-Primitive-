using UnityEngine;

// Unity 6 Setup Guide for Blood Sample Simulation
// Add this to any GameObject in your scene to see the setup guide in the Inspector

[System.Serializable]
public class Unity6SetupGuide : MonoBehaviour
{
    [Header("Unity 6 Compatibility Issue Fix")]
    [TextArea(25, 40)]
    public string fixInstructions = @"UNITY 6 COMPATIBILITY FIX

ISSUE: Unity 6 requires explicit UI package installation for UnityEngine.UI components.

SOLUTION 1 - Install Unity UI Package (Recommended):
1. Open Window → Package Manager
2. Click the '+' button (top-left)
3. Select 'Add package by name'
4. Enter: com.unity.ugui
5. Click 'Add'
6. Wait for installation to complete
7. Use original scripts: Workstation.cs, ScannerStation.cs, WorkflowManager.cs

SOLUTION 2 - Use Simple Scripts (Immediate Fix):
1. Use these scripts instead of the originals:
   - WorkstationSimple.cs (instead of Workstation.cs)
   - ScannerStationSimple.cs (instead of ScannerStation.cs)  
   - WorkflowManagerSimple.cs (instead of WorkflowManager.cs)
2. No UI components needed - uses keyboard controls and Debug.Log

KEYBOARD CONTROLS FOR SIMPLE VERSION:
- SPACE: Process sample at workstation
- S: Scan sample at scanner
- N: Start next sample after completion

SETUP INSTRUCTIONS FOR SIMPLE VERSION:

1. CREATE GAME OBJECTS:
   - BloodSampleRack (attach BloodSampleRack.cs)
   - Workstation (attach WorkstationSimple.cs)
   - ScannerStation (attach ScannerStationSimple.cs)
   - StorageCabinet (attach StorageCabinet.cs)
   - InteractionManager (attach InteractionManager.cs)
   - WorkflowManager (attach WorkflowManagerSimple.cs)

2. CREATE BLOOD SAMPLE PREFAB:
   - Create Cube primitive → scale (0.1, 0.3, 0.1)
   - Add Rigidbody component
   - Add BloodSample.cs script
   - Set layer to 'Interactable' (create if needed)
   - Make red material
   - Save as prefab

3. POSITION STATIONS:
   - Rack: (-4, 0, 0)
   - Workstation: (-1, 0, 0)
   - Scanner: (2, 0, 0)
   - Storage: (5, 0, 0)

4. ADD VISUAL REPRESENTATIONS:
   - Add primitive shapes to stations (cubes/cylinders)
   - Add Box Colliders for drop zones
   - Position camera at (0, 10, 0) looking down

5. CONFIGURE REFERENCES:
   - Assign BloodSample prefab to BloodSampleRack
   - Set InteractionManager camera reference
   - Set interaction layer mask

TESTING:
1. Play scene
2. Follow Debug.Log instructions in Console
3. Click and drag samples between stations
4. Use keyboard controls at each station";

    [Header("Quick Position References")]
    public Vector3 rackPosition = new Vector3(-4, 0, 0);
    public Vector3 workstationPosition = new Vector3(-1, 0, 0);
    public Vector3 scannerPosition = new Vector3(2, 0, 0);
    public Vector3 storagePosition = new Vector3(5, 0, 0);
    public Vector3 cameraPosition = new Vector3(0, 10, 0);
}
