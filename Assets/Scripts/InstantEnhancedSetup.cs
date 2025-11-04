using UnityEngine;

// Add this to any GameObject and it will immediately create the enhanced setup
[System.Serializable]
public class InstantEnhancedSetup : MonoBehaviour
{
    private void Awake()
    {
        // Immediately create the enhanced setup
        CreateEnhancedSetup();
        
        // Remove this script
        Destroy(this);
    }
    
    private void CreateEnhancedSetup()
    {
        Debug.Log("🎯 INSTANT Enhanced Setup Starting...");
        
        // Remove existing objects first
        ClearScene();
        
        // Add the enhanced setup component
        GameObject enhancedSetupObj = new GameObject("InstantEnhancedDemo");
        enhancedSetupObj.AddComponent<QuickEnhancedSetup>();
        
        Debug.Log("✅ Enhanced setup will begin automatically!");
    }
    
    private void ClearScene()
    {
        // Find and destroy existing simulation objects
        string[] objectNames = {
            "BloodSampleRack", "Workstation", "ScannerStation", "StorageCabinet",
            "InteractionManager", "WorkflowManager", "Floor", "BloodSampleSimulationSetup",
            "QuickSetup", "Directional Light"
        };
        
        foreach (string name in objectNames)
        {
            GameObject obj = GameObject.Find(name);
            if (obj != null)
            {
                DestroyImmediate(obj);
            }
        }
        
        // Clear any blood sample objects
        BloodSample[] samples = FindObjectsByType<BloodSample>(FindObjectsSortMode.None);
        foreach (BloodSample sample in samples)
        {
            if (sample != null)
                DestroyImmediate(sample.gameObject);
        }
    }
}
