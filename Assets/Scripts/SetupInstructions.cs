using UnityEngine;

// This script provides setup instructions for creating the blood sample simulation
// Add this to any GameObject in your scene to see the setup guide in the Inspector

[System.Serializable]
public class SetupInstructions : MonoBehaviour
{
   [Header("Setup Instructions")]
   [TextArea(20, 30)]
   public string instructions = @"BLOOD SAMPLE SIMULATION SETUP GUIDE

1. CREATE GAME OBJECTS:
   - Create Empty GameObject named 'BloodSampleRack'
   - Create Empty GameObject named 'Workstation' 
   - Create Empty GameObject named 'ScannerStation'
   - Create Empty GameObject named 'StorageCabinet'
   - Create Empty GameObject named 'InteractionManager'
   - Create Empty GameObject named 'WorkflowManager'

2. ATTACH SCRIPTS:
   - Add BloodSampleRack.cs to BloodSampleRack object
   - Add Workstation.cs to Workstation object
   - Add ScannerStation.cs to ScannerStation object  
   - Add StorageCabinet.cs to StorageCabinet object
   - Add InteractionManager.cs to InteractionManager object
   - Add WorkflowManager.cs to WorkflowManager object

3. CREATE BLOOD SAMPLE PREFAB:
   - Create Cube primitive and name it 'BloodSample'
   - Scale to (0.1, 0.3, 0.1) - test tube shape
   - Add Rigidbody component
   - Add BloodSample.cs script
   - Make it red material/color
   - Save as prefab in Assets/Prefabs/

4. SETUP STATIONS WITH COLLIDERS:
   - Add Box Colliders to all station objects
   - Add primitive shapes (cubes/cylinders) as visual representations
   - Position stations in scene:
     * Rack at (-4, 0, 0)
     * Workstation at (-1, 0, 0) 
     * Scanner at (2, 0, 0)
     * Storage at (5, 0, 0)

5. SETUP UI CANVAS:
   - Create UI Canvas (Screen Space - Overlay)
   - Add Text component for instructions (top of screen)
   - Add Text component for status (bottom left)
   - Add Button for next step (bottom right)

6. ASSIGN REFERENCES:
   - Assign BloodSample prefab to BloodSampleRack._bloodSamplePrefab
   - Assign UI elements to WorkflowManager UI fields
   - Assign Main Camera to InteractionManager._playerCamera

7. CONFIGURE LAYERS:
   - Create 'Interactable' layer for blood samples
   - Set InteractionManager._interactionLayer to match

8. TEST THE SIMULATION:
   - Play the scene
   - Follow UI instructions
   - Click and drag samples between stations
   - Use station buttons to process samples";

   [Header("Quick Setup Positions")]
   public Vector3 rackPosition = new Vector3(-4, 0, 0);
   public Vector3 workstationPosition = new Vector3(-1, 0, 0);
   public Vector3 scannerPosition = new Vector3(2, 0, 0);
   public Vector3 storagePosition = new Vector3(5, 0, 0);
}
