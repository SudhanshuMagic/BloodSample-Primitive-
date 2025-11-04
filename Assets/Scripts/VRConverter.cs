using UnityEngine;
using System.Collections;

public class VRConverter : MonoBehaviour
{
    [Header("VR Conversion Settings")]
    public bool enableVRConversion = true;
    public float labScaleMultiplier = 0.5f; // Scale down the lab for VR
    public float playerHeight = 1.7f; // Typical VR player height
    
    private void Start()
    {
        if (enableVRConversion)
        {
            StartCoroutine(ConvertToVR());
        }
    }
    
    private IEnumerator ConvertToVR()
    {
        Debug.Log("🥽 Starting VR conversion process...");
        
        // Wait for scene to be fully loaded
        yield return new WaitForSeconds(1f);
        
        // Step 1: Check if XR Toolkit is installed
        CheckXRToolkitInstallation();
        
        // Step 2: Create XR Origin if it doesn't exist
        yield return StartCoroutine(CreateXROrigin());
        
        // Step 3: Convert blood samples for VR interaction
        ConvertBloodSamplesForVR();
        
        // Step 4: Scale lab for VR
        ScaleLabForVR();
        
        // Step 5: Adjust UI for VR
        AdjustUIForVR();
        
        // Step 6: Disable old camera controller
        DisableOldCameraController();
        
        // Step 7: Add VR interaction manager
        AddVRInteractionManager();
        
        Debug.Log("✅ VR conversion complete!");
        Debug.Log("🥽 Your blood sample lab is now VR ready!");
        Debug.Log("🎮 Use VR controllers to grab and move blood samples!");
    }
    
    private void CheckXRToolkitInstallation()
    {
        // Check if XR Interaction Toolkit is installed
        var xrOriginType = System.Type.GetType("Unity.XR.CoreUtils.XROrigin, Unity.XR.CoreUtils");
        if (xrOriginType == null)
        {
            Debug.LogError("❌ XR Interaction Toolkit not found!");
            Debug.LogError("📋 Please install XR Interaction Toolkit from Package Manager:");
            Debug.LogError("   1. Window → Package Manager");
            Debug.LogError("   2. Unity Registry → Search 'XR Interaction Toolkit'");
            Debug.LogError("   3. Install XR Interaction Toolkit");
            Debug.LogError("   4. Install XR Plugin Management");
            return;
        }
        
        Debug.Log("✅ XR Interaction Toolkit detected!");
    }
    
    private IEnumerator CreateXROrigin()
    {
        // Check if XR Origin already exists
        if (FindFirstObjectByType<Camera>() != null && FindFirstObjectByType<Camera>().transform.parent != null)
        {
            if (FindFirstObjectByType<Camera>().transform.parent.name.Contains("XR"))
            {
                Debug.Log("✅ XR Origin already exists!");
                yield break;
            }
        }
        
        Debug.Log("🎯 Creating XR Origin...");
        
        // Find and store old camera position
        Camera oldCamera = Camera.main;
        Vector3 oldCameraPos = Vector3.zero;
        if (oldCamera != null)
        {
            oldCameraPos = oldCamera.transform.position;
        }
        
        // Create XR Origin manually (since we can't use GameObject menu in code)
        GameObject xrOrigin = new GameObject("XR Origin");
        xrOrigin.transform.position = oldCameraPos;
        
        // Camera Offset
        GameObject cameraOffset = new GameObject("Camera Offset");
        cameraOffset.transform.parent = xrOrigin.transform;
        cameraOffset.transform.localPosition = new Vector3(0, playerHeight, 0);
        
        // Move existing camera under Camera Offset or create new one
        if (oldCamera != null)
        {
            oldCamera.transform.parent = cameraOffset.transform;
            oldCamera.transform.localPosition = Vector3.zero;
            oldCamera.transform.localRotation = Quaternion.identity;
        }
        
        Debug.Log("✅ XR Origin created at position: " + xrOrigin.transform.position);
        
        yield return null;
    }
    
    private void ConvertBloodSamplesForVR()
    {
        Debug.Log("🧪 Converting blood samples for VR interaction...");
        
        BloodSample[] bloodSamples = FindObjectsByType<BloodSample>(FindObjectsSortMode.None);
        
        foreach (BloodSample sample in bloodSamples)
        {
            // Add XR Grab Interactable (if XR Toolkit is available)
            if (sample.GetComponent<Rigidbody>() == null)
            {
                sample.gameObject.AddComponent<Rigidbody>();
            }
            
            // Ensure proper collider for VR interaction
            Collider collider = sample.GetComponent<Collider>();
            if (collider == null)
            {
                collider = sample.gameObject.AddComponent<CapsuleCollider>();
            }
            
            // Add VR interaction component (we'll create a custom one)
            if (sample.GetComponent<VRBloodSampleInteraction>() == null)
            {
                sample.gameObject.AddComponent<VRBloodSampleInteraction>();
            }
            
            // Scale down for VR (blood samples were too big)
            sample.transform.localScale *= 0.7f;
        }
        
        Debug.Log($"✅ Converted {bloodSamples.Length} blood samples for VR interaction!");
    }
    
    private void ScaleLabForVR()
    {
        Debug.Log("📏 Scaling lab environment for VR...");
        
        // Find lab environment
        LabEnvironmentBuilder labBuilder = FindFirstObjectByType<LabEnvironmentBuilder>();
        if (labBuilder != null)
        {
            labBuilder.transform.localScale *= labScaleMultiplier;
            Debug.Log($"✅ Lab scaled by {labScaleMultiplier}x for VR comfort!");
        }
        
        // Scale workflow stations
        BloodSampleRack rack = FindFirstObjectByType<BloodSampleRack>();
        WorkstationSimple workstation = FindFirstObjectByType<WorkstationSimple>();
        ScannerStationSimple scanner = FindFirstObjectByType<ScannerStationSimple>();
        StorageCabinet storage = FindFirstObjectByType<StorageCabinet>();
        
        if (rack != null) rack.transform.localScale *= labScaleMultiplier;
        if (workstation != null) workstation.transform.localScale *= labScaleMultiplier;
        if (scanner != null) scanner.transform.localScale *= labScaleMultiplier;
        if (storage != null) storage.transform.localScale *= labScaleMultiplier;
        
        Debug.Log("✅ Workflow stations scaled for VR!");
    }
    
    private void AdjustUIForVR()
    {
        Debug.Log("🖥️ Adjusting UI for VR...");
        
        // Find all UI text elements and make them larger
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        
        foreach (Canvas canvas in canvases)
        {
            // Convert screen space UI to world space for VR
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.transform.localScale = Vector3.one * 0.01f; // Scale down world space UI
            
            // Position UI at comfortable VR viewing distance
            canvas.transform.position = new Vector3(0, playerHeight + 0.5f, 3);
        }
        
        Debug.Log("✅ UI adjusted for VR viewing!");
    }
    
    private void DisableOldCameraController()
    {
        Debug.Log("📷 Disabling old camera controller...");
        
        CameraController oldController = FindFirstObjectByType<CameraController>();
        if (oldController != null)
        {
            oldController.enabled = false;
            Debug.Log("✅ Old camera controller disabled!");
        }
    }
    
    private void AddVRInteractionManager()
    {
        Debug.Log("🎮 Adding VR interaction manager...");
        
        // Add VR Interaction Manager if it doesn't exist
        if (FindFirstObjectByType<VRInteractionManager>() == null)
        {
            GameObject vrManager = new GameObject("VR Interaction Manager");
            vrManager.AddComponent<VRInteractionManager>();
            Debug.Log("✅ VR Interaction Manager added!");
        }
    }
}
