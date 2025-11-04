using UnityEngine;

// EMERGENCY SETUP - Add this to any GameObject and press Play
public class EmergencySetup : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("🚨 EMERGENCY SETUP STARTING...");
        
        // Create QuickSetup if it doesn't exist
        if (FindFirstObjectByType<QuickSetup>() == null)
        {
            GameObject setupObj = new GameObject("EmergencyQuickSetup");
            setupObj.AddComponent<QuickSetup>();
            Debug.Log("✅ QuickSetup created and starting...");
        }
        
        // Destroy this script after creating QuickSetup
        Destroy(this);
    }
}
