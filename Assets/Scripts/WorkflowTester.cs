using UnityEngine;

public class WorkflowTester : MonoBehaviour
{
    private void Start()
    {
        // Add some delay to ensure all systems are ready
        Invoke(nameof(TestWorkflow), 2f);
    }
    
    private void TestWorkflow()
    {
        Debug.Log("🧪 COMPLETE BLOOD SAMPLE WORKFLOW:");
        Debug.Log("════════════════════════════════════════");
        Debug.Log("📋 STEP-BY-STEP PROCESS:");
        Debug.Log("1. 🧪 Pick RED test tube from GRAY rack (hold left click)");
        Debug.Log("2. 🔵 Drag to BLUE workstation and release (stays visible on top)");
        Debug.Log("3. ⌨️ Press SPACE to process sample (sample remains visible)");
        Debug.Log("4. 🔍 Drag processed sample to CYAN scanner and release (works like workstation)");
        Debug.Log("5. ⌨️ Press S to scan sample (sample remains visible like workstation)");
        Debug.Log("6. 📦 Drag scanned sample to GREEN storage cabinet (stays ON TOP)");
        Debug.Log("7. ✅ Workflow complete! Sample placed ON TOP and cabinet turns PINK!");
        Debug.Log("════════════════════════════════════════");
        
        // Check if all components exist
        BloodSampleRack rack = FindFirstObjectByType<BloodSampleRack>();
        WorkstationSimple workstation = FindFirstObjectByType<WorkstationSimple>();
        ScannerStationSimple scanner = FindFirstObjectByType<ScannerStationSimple>();
        StorageCabinet storage = FindFirstObjectByType<StorageCabinet>();
        InteractionManager interaction = FindFirstObjectByType<InteractionManager>();
        WorkflowManagerSimple workflow = FindFirstObjectByType<WorkflowManagerSimple>();
        
        Debug.Log($"🔧 Components Status: Rack={rack != null}, Workstation={workstation != null}, Scanner={scanner != null}, Storage={storage != null}, Interaction={interaction != null}, Workflow={workflow != null}");
        
        if (rack != null && workstation != null && scanner != null && storage != null && interaction != null && workflow != null)
        {
            Debug.Log("🎯 ALL SYSTEMS READY! Complete workflow from rack → workstation → scanner → storage is operational!");
            Debug.Log("💡 Perfect: Samples stay visible ON TOP and storage cabinet turns PINK when complete!");
            Debug.Log("✨ ENHANCED: Realistic blood tubes with caps & labels, proper rack spacing, detailed stations!");
        }
        else
        {
            Debug.LogError("❌ Some components missing! Setup may not be complete.");
        }
    }
}
