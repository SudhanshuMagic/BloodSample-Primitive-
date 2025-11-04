using UnityEngine;

// ENHANCED ONE-CLICK SETUP - Better visuals and clearer stations!
public class QuickEnhancedSetup : MonoBehaviour
{
    [Header("🚀 ENHANCED BLOOD SAMPLE SIMULATION")]
    [Space(10)]
    [TextArea(4, 6)]
    public string instructions = "ENHANCED VERSION with:\n• RED test tubes clearly visible\n• COLOR-CODED stations (Blue=Workstation, Cyan=Scanner, Green=Storage)\n• 3D floating labels\n• Better lighting and camera angle\n• Mouse cursor interaction";
    
    [Space(10)]
    [SerializeField] private bool _setupOnStart = true;
    private bool _hasSetup = false;
    
    private void Start()
    {
        if (_setupOnStart && !_hasSetup)
        {
            SetupEnhancedSimulation();
        }
    }
    
    private void SetupEnhancedSimulation()
    {
        if (_hasSetup) return;
        _hasSetup = true;
        
        Debug.Log("🚀 Starting ENHANCED Blood Sample Simulation Setup...");
        
        // Clear existing setup objects
        ClearOldSetup();
        
        // Create enhanced setup
        GameObject setupObject = new GameObject("EnhancedBloodSampleSimulation");
        EnhancedAutoSetup enhancedSetup = setupObject.AddComponent<EnhancedAutoSetup>();
        
        Debug.Log("✅ Enhanced setup initiated! Watch for colored stations and red test tubes...");
        
        // Destroy this script
        Destroy(this);
    }
    
    private void ClearOldSetup()
    {
        // Remove old setup objects if they exist
        GameObject[] oldObjects = {
            GameObject.Find("BloodSampleRack"),
            GameObject.Find("Workstation"), 
            GameObject.Find("ScannerStation"),
            GameObject.Find("StorageCabinet"),
            GameObject.Find("InteractionManager"),
            GameObject.Find("WorkflowManager"),
            GameObject.Find("BloodSampleSimulationSetup")
        };
        
        foreach (GameObject obj in oldObjects)
        {
            if (obj != null)
            {
                DestroyImmediate(obj);
            }
        }
    }
    
    [ContextMenu("🚀 Enhanced Setup Now")]
    public void ManualSetup()
    {
        SetupEnhancedSimulation();
    }
}
