using UnityEngine;

public class VRInteractionManager : MonoBehaviour
{
    [Header("VR Interaction Settings")]
    public LayerMask interactableLayer = -1;
    public float rayDistance = 10f;
    public Material rayMaterial;
    
    private LineRenderer leftRay;
    private LineRenderer rightRay;
    private Camera vrCamera;
    
    private void Start()
    {
        SetupVRInteraction();
        CreateVRHands();
        SetupRayInteractors();
    }
    
    private void SetupVRInteraction()
    {
        // Find VR camera
        vrCamera = Camera.main;
        if (vrCamera == null)
        {
            vrCamera = FindFirstObjectByType<Camera>();
        }
        
        Debug.Log("🥽 VR Interaction Manager initialized!");
        Debug.Log("🎮 VR Controls:");
        Debug.Log("   • Point at blood samples with controllers");
        Debug.Log("   • Press trigger to grab");
        Debug.Log("   • Release trigger to drop");
        Debug.Log("   • Move samples between stations");
    }
    
    private void CreateVRHands()
    {
        // Create left hand
        GameObject leftHand = new GameObject("LeftVRHand");
        leftHand.tag = "VRHand";
        leftHand.transform.parent = vrCamera.transform;
        leftHand.transform.localPosition = new Vector3(-0.3f, -0.2f, 0.3f);
        
        // Add collider for interaction detection
        SphereCollider leftCollider = leftHand.AddComponent<SphereCollider>();
        leftCollider.radius = 0.1f;
        leftCollider.isTrigger = true;
        
        // Create right hand
        GameObject rightHand = new GameObject("RightVRHand");
        rightHand.tag = "VRHand";
        rightHand.transform.parent = vrCamera.transform;
        rightHand.transform.localPosition = new Vector3(0.3f, -0.2f, 0.3f);
        
        // Add collider for interaction detection
        SphereCollider rightCollider = rightHand.AddComponent<SphereCollider>();
        rightCollider.radius = 0.1f;
        rightCollider.isTrigger = true;
        
        Debug.Log("✅ VR hands created!");
    }
    
    private void SetupRayInteractors()
    {
        // Create ray material if not assigned
        if (rayMaterial == null)
        {
            rayMaterial = new Material(Shader.Find("Sprites/Default"));
            rayMaterial.color = new Color(0, 1, 1, 0.5f); // Cyan with transparency
        }
        
        // Setup left ray
        GameObject leftRayObj = new GameObject("LeftRay");
        leftRayObj.transform.parent = vrCamera.transform;
        leftRayObj.transform.localPosition = new Vector3(-0.3f, -0.2f, 0.3f);
        
        leftRay = leftRayObj.AddComponent<LineRenderer>();
        leftRay.material = rayMaterial;
        leftRay.startWidth = 0.01f;
        leftRay.endWidth = 0.01f;
        leftRay.positionCount = 2;
        
        // Setup right ray
        GameObject rightRayObj = new GameObject("RightRay");
        rightRayObj.transform.parent = vrCamera.transform;
        rightRayObj.transform.localPosition = new Vector3(0.3f, -0.2f, 0.3f);
        
        rightRay = rightRayObj.AddComponent<LineRenderer>();
        rightRay.material = rayMaterial;
        rightRay.startWidth = 0.01f;
        rightRay.endWidth = 0.01f;
        rightRay.positionCount = 2;
        
        Debug.Log("✅ VR ray interactors created!");
    }
    
    private void Update()
    {
        UpdateRayInteractors();
        HandleVRInput();
    }
    
    private void UpdateRayInteractors()
    {
        // Update left ray
        if (leftRay != null)
        {
            Vector3 leftStart = leftRay.transform.position;
            Vector3 leftEnd = leftStart + leftRay.transform.forward * rayDistance;
            
            leftRay.SetPosition(0, leftStart);
            leftRay.SetPosition(1, leftEnd);
        }
        
        // Update right ray
        if (rightRay != null)
        {
            Vector3 rightStart = rightRay.transform.position;
            Vector3 rightEnd = rightStart + rightRay.transform.forward * rayDistance;
            
            rightRay.SetPosition(0, rightStart);
            rightRay.SetPosition(1, rightEnd);
        }
    }
    
    private void HandleVRInput()
    {
        // Handle mouse input as fallback for testing without VR
        if (Input.GetMouseButton(0))
        {
            HandleMouseRaycast();
        }
        
        // VR controller input would be handled here
        // This depends on which VR SDK is being used
    }
    
    private void HandleMouseRaycast()
    {
        Ray ray = vrCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, rayDistance, interactableLayer))
        {
            VRBloodSampleInteraction bloodSampleInteraction = hit.collider.GetComponent<VRBloodSampleInteraction>();
            if (bloodSampleInteraction != null)
            {
                // Highlight the sample when pointing at it
                BloodSample sample = bloodSampleInteraction.GetComponent<BloodSample>();
                if (sample != null && Input.GetMouseButtonDown(0))
                {
                    sample.HighlightSample(true);
                }
            }
        }
    }
    
    public void ShowInstructions()
    {
        Debug.Log("🥽 VR BLOOD SAMPLE LAB INSTRUCTIONS:");
        Debug.Log("════════════════════════════════════");
        Debug.Log("🎮 VR CONTROLS:");
        Debug.Log("   • Put on your VR headset");
        Debug.Log("   • Use controllers to point at red blood samples");
        Debug.Log("   • Press trigger button to grab samples");
        Debug.Log("   • Move samples between stations:");
        Debug.Log("     - GRAY Rack → BLUE Workstation");
        Debug.Log("     - BLUE Workstation → CYAN Scanner");
        Debug.Log("     - CYAN Scanner → GREEN Storage");
        Debug.Log("   • Release trigger to drop samples");
        Debug.Log("════════════════════════════════════");
        Debug.Log("⚙️ STATION CONTROLS:");
        Debug.Log("   • SPACE = Process sample at workstation");
        Debug.Log("   • S = Scan sample at scanner");
        Debug.Log("🌟 Storage cabinet turns PINK when complete!");
    }
}
