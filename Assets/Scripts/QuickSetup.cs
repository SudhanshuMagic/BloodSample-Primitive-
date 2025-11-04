using UnityEngine;

// ONE-CLICK SETUP SCRIPT
// Just add this script to any GameObject in an empty scene and press PLAY!
// Everything will be automatically created and configured.

public class QuickSetup : MonoBehaviour
{
    [Header("🚀 ONE-CLICK BLOOD SAMPLE SIMULATION SETUP")]
    [Space(10)]
    [Header("Instructions:")]
    [TextArea(3, 5)]
    public string instructions = "1. Add this script to any GameObject in an empty scene\n2. Press PLAY button\n3. Watch everything get created automatically\n4. Start simulating blood sample handling!";
    
    [Space(10)]
    [Header("Setup Options")]
    [SerializeField] private bool _useSimpleKeyboardControls = true;
    [Tooltip("If true, uses keyboard controls (SPACE, S, N). If false, creates UI buttons.")]
    
    [SerializeField] private bool _setupOnAwake = true;
    [Tooltip("If true, setup happens immediately when scene starts")]
    
    private bool _hasSetup = false;
    
    private void Awake()
    {
        if (_setupOnAwake && !_hasSetup)
        {
            SetupSimulation();
        }
    }
    
    private void Start()
    {
        if (!_setupOnAwake && !_hasSetup)
        {
            SetupSimulation();
        }
    }
    
    private void SetupSimulation()
    {
        if (_hasSetup) return;
        
        _hasSetup = true;
        
        Debug.Log("🚀 Starting ONE-CLICK Blood Sample Simulation Setup...");
        
        // Create the main setup GameObject
        GameObject setupObject = new GameObject("BloodSampleSimulationSetup");
        
        // Add the auto setup component
        AutoSceneSetup autoSetup = setupObject.AddComponent<AutoSceneSetup>();
        
        // Configure setup options using reflection
        var useSimpleField = typeof(AutoSceneSetup).GetField("_useSimpleScripts", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (useSimpleField != null)
        {
            useSimpleField.SetValue(autoSetup, _useSimpleKeyboardControls);
        }
        
        var setupOnStartField = typeof(AutoSceneSetup).GetField("_setupOnStart", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (setupOnStartField != null)
        {
            setupOnStartField.SetValue(autoSetup, true);
        }
        
        Debug.Log("✅ Setup initiated! Please wait for automatic scene creation...");
        
        // Destroy this script after setup is initiated
        Destroy(this);
    }
    
    [ContextMenu("🚀 Setup Simulation Now")]
    public void ManualSetup()
    {
        SetupSimulation();
    }
    
    private void Update()
    {
        // Show helpful message in scene view
        if (!_hasSetup)
        {
            Debug.DrawRay(transform.position, Vector3.up * 2, Color.green);
        }
    }
}
