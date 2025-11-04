using UnityEngine;
using System.Collections;

public class EnhancedAutoSetup : MonoBehaviour
{
    [Header("Enhanced Visual Setup")]
    [SerializeField] private bool _setupOnStart = true;
    
    // Enhanced materials
    private Material _bloodSampleMaterial;
    private Material _rackMaterial;
    private Material _workstationMaterial;
    private Material _scannerMaterial;
    private Material _storageMaterial;
    
    // Station positions (more spread out)
    private Vector3 _rackPosition = new Vector3(-6, 0, 0);
    private Vector3 _workstationPosition = new Vector3(-2, 0, 0);
    private Vector3 _scannerPosition = new Vector3(2, 0, 0);
    private Vector3 _storagePosition = new Vector3(6, 0, 0);
    
    // Created objects
    private GameObject _bloodSamplePrefab;
    private GameObject _rackObject;
    private GameObject _workstationObject;
    private GameObject _scannerObject;
    private GameObject _storageObject;
    
    private void Start()
    {
        if (_setupOnStart)
        {
            StartCoroutine(EnhancedSetup());
        }
    }
    
    private IEnumerator EnhancedSetup()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        
        Debug.Log("🚀 Enhanced Blood Sample Simulation Setup Starting...");
        
        // Step 1: Create enhanced materials
        CreateEnhancedMaterials();
        yield return new WaitForSeconds(0.2f);
        
        // Step 2: Create blood sample prefab
        CreateEnhancedBloodSamplePrefab();
        yield return new WaitForSeconds(0.2f);
        
        // Step 3: Create stations with better visuals
        CreateEnhancedStations();
        yield return new WaitForSeconds(0.2f);
        
        // Step 4: Create managers
        CreateEnhancedManagers();
        yield return new WaitForSeconds(0.2f);
        
        // Step 5: Setup camera for better view
        SetupEnhancedCamera();
        yield return new WaitForSeconds(0.2f);
        
        // Step 6: Create environment
        CreateEnhancedEnvironment();
        yield return new WaitForSeconds(0.2f);
        
        // Step 7: Create visible labels
        CreateEnhancedLabels();
        yield return new WaitForSeconds(0.2f);
        
        // Step 8: Create blood sample spawner
        CreateBloodSampleSpawner();
        yield return new WaitForSeconds(0.2f);
        
        // Step 9: Assign all references
        AssignEnhancedReferences();
        
        // Step 10: Add workflow tester
        CreateWorkflowTester();
        
        // Step 11: Add sample visibility checker
        CreateVisibilityChecker();
        
        // Step 12: Create realistic lab environment
        CreateLabEnvironment();
        
        // Step 13: Enhance stations to look realistic
        EnhanceStationsRealistic();
        
        Debug.Log("✅ Enhanced setup complete!");
        Debug.Log("🧪 RED BLOOD SAMPLE TUBES should now be visible on the gray rack!");
        Debug.Log("═══════════════════════════════════════════════════");
        Debug.Log("🔄 COMPLETE WORKFLOW: RACK → WORKSTATION → SCANNER → STORAGE");
        Debug.Log("═══════════════════════════════════════════════════");
        Debug.Log("🖱️ CONTROLS (Camera + Dragging works together!):");
        Debug.Log("• HOLD LEFT CLICK - Pick up and move RED test tubes");
        Debug.Log("• WHILE DRAGGING: Mouse look + WASD movement still work!");
        Debug.Log("• MOUSE SCROLL WHEEL - Adjust distance while dragging (3-20 units)");
        Debug.Log("• RELEASE LEFT CLICK - Drop at stations (samples stay visible on top!)");
        Debug.Log("• WASD/QE - Move camera (20% faster while dragging)");
        Debug.Log("⌨️ WORKFLOW CONTROLS:");
        Debug.Log("• SPACE = Process sample at BLUE workstation");
        Debug.Log("• S = Scan sample at CYAN scanner");
        Debug.Log("🎯 All samples remain visible ON TOP of ALL stations throughout the workflow!");
        Debug.Log("📌 NEW: Storage cabinet changes to PINK when blood samples are placed on it!");
        Debug.Log("🏥 NEW: REALISTIC LAB ENVIRONMENT with equipment, furniture, and professional atmosphere!");
        Debug.Log("🧪 NEW: REALISTIC BLOOD SAMPLES with caps, labels, and proper positioning in rack!");
        Debug.Log("📍 FIXED: Proper spacing between stations and samples positioned IN the rack!");
    }
    
    private void CreateEnhancedMaterials()
    {
        // Blood sample material - bright red
        _bloodSampleMaterial = new Material(Shader.Find("Standard"));
        _bloodSampleMaterial.color = Color.red;
        _bloodSampleMaterial.SetFloat("_Metallic", 0.3f);
        _bloodSampleMaterial.SetFloat("_Glossiness", 0.7f);
        
        // Rack material - dark gray
        _rackMaterial = new Material(Shader.Find("Standard"));
        _rackMaterial.color = new Color(0.3f, 0.3f, 0.3f);
        
        // Workstation material - blue
        _workstationMaterial = new Material(Shader.Find("Standard"));
        _workstationMaterial.color = new Color(0.2f, 0.5f, 1f);
        
        // Scanner material - cyan
        _scannerMaterial = new Material(Shader.Find("Standard"));
        _scannerMaterial.color = new Color(0.2f, 0.8f, 0.8f);
        
        // Storage material - green
        _storageMaterial = new Material(Shader.Find("Standard"));
        _storageMaterial.color = new Color(0.2f, 0.8f, 0.2f);
    }
    
    private void CreateEnhancedBloodSamplePrefab()
    {
        _bloodSamplePrefab = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        _bloodSamplePrefab.name = "BloodSamplePrefab";
        _bloodSamplePrefab.transform.localScale = new Vector3(0.15f, 0.25f, 0.15f);
        
        // Make it look like a test tube
        Renderer renderer = _bloodSamplePrefab.GetComponent<Renderer>();
        renderer.material = _bloodSampleMaterial;
        
        // Add physics
        Rigidbody rb = _bloodSamplePrefab.AddComponent<Rigidbody>();
        rb.mass = 0.1f;
        rb.linearDamping = 2f;
        
        // Add BloodSample script
        _bloodSamplePrefab.AddComponent<BloodSample>();
        
        // Set to interactable layer
        _bloodSamplePrefab.layer = 8;
        
        _bloodSamplePrefab.SetActive(false);
    }
    
    private void CreateEnhancedStations()
    {
        // Blood Sample Rack - wider and more visible
        _rackObject = CreateEnhancedStation("BloodSampleRack", _rackPosition, 
            new Vector3(3f, 0.3f, 0.8f), _rackMaterial);
        var rack = _rackObject.AddComponent<BloodSampleRack>();
        
        // Workstation - blue and distinctive
        _workstationObject = CreateEnhancedStation("Workstation", _workstationPosition, 
            new Vector3(2f, 1f, 1.2f), _workstationMaterial);
        _workstationObject.AddComponent<WorkstationSimple>();
        
        // Add a SOLID collider (not trigger) for workstation to prevent samples from falling through
        BoxCollider workstationSolidCollider = _workstationObject.AddComponent<BoxCollider>();
        workstationSolidCollider.isTrigger = false;  // SOLID collision
        workstationSolidCollider.size = new Vector3(0.95f, 1f, 0.95f);  // Slightly smaller than full size
        
        // Scanner Station - cyan with SAME SIZE as workstation for consistent behavior
        _scannerObject = CreateEnhancedStation("ScannerStation", _scannerPosition, 
            new Vector3(2f, 1f, 1.2f), _scannerMaterial);  // Same dimensions as workstation
        _scannerObject.AddComponent<ScannerStationSimple>();
        
        // Add a SOLID collider (not trigger) for scanner to prevent samples from falling through
        BoxCollider scannerSolidCollider = _scannerObject.AddComponent<BoxCollider>();
        scannerSolidCollider.isTrigger = false;  // SOLID collision
        scannerSolidCollider.size = new Vector3(0.95f, 1f, 0.95f);  // Slightly smaller than full size
        Debug.Log("🔧 Added solid colliders to workstation, scanner, and storage to prevent samples from falling through");
        
        // Storage Cabinet - green and wide
        _storageObject = CreateEnhancedStation("StorageCabinet", _storagePosition, 
            new Vector3(2.5f, 2f, 1f), _storageMaterial);
        _storageObject.AddComponent<StorageCabinet>();
        
        // Add a SOLID collider (not trigger) for storage to prevent samples from falling through
        BoxCollider storageSolidCollider = _storageObject.AddComponent<BoxCollider>();
        storageSolidCollider.isTrigger = false;  // SOLID collision
        storageSolidCollider.size = new Vector3(0.95f, 1f, 0.95f);  // Slightly smaller than full size
    }
    
    private GameObject CreateEnhancedStation(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject station = GameObject.CreatePrimitive(PrimitiveType.Cube);
        station.name = name;
        station.transform.position = position;
        station.transform.localScale = scale;
        
        // Apply material
        Renderer renderer = station.GetComponent<Renderer>();
        renderer.material = material;
        
        // Add collider for drop zones
        BoxCollider collider = station.GetComponent<BoxCollider>();
        collider.isTrigger = true;
        
        // Add glow effect
        Light stationLight = station.AddComponent<Light>();
        stationLight.type = LightType.Point;
        stationLight.color = material.color;
        stationLight.intensity = 0.5f;
        stationLight.range = 3f;
        
        return station;
    }
    
    private void CreateEnhancedManagers()
    {
        // Interaction Manager
        GameObject interactionMgr = new GameObject("InteractionManager");
        InteractionManager interaction = interactionMgr.AddComponent<InteractionManager>();
        
        // Workflow Manager
        GameObject workflowMgr = new GameObject("WorkflowManager");
        workflowMgr.AddComponent<WorkflowManagerSimple>();
    }
    
    private void SetupEnhancedCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 12, -8);
            mainCamera.transform.rotation = Quaternion.Euler(35, 0, 0);
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.1f, 0.1f, 0.2f);
            mainCamera.fieldOfView = 60;
            
            // Add camera movement controls
            if (mainCamera.GetComponent<CameraController>() == null)
            {
                mainCamera.gameObject.AddComponent<CameraController>();
            }
        }
    }
    
    private void CreateEnhancedEnvironment()
    {
        // Enhanced floor
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0, -0.5f, 0);
        floor.transform.localScale = new Vector3(3, 1, 2);
        
        Material floorMaterial = new Material(Shader.Find("Standard"));
        floorMaterial.color = new Color(0.9f, 0.9f, 0.95f);
        floor.GetComponent<Renderer>().material = floorMaterial;
        
        // Enhanced lighting
        GameObject mainLight = new GameObject("Main Light");
        Light light = mainLight.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = Color.white;
        light.intensity = 1.5f;
        mainLight.transform.rotation = Quaternion.Euler(45, 45, 0);
        
        // Add ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.7f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.4f);
        RenderSettings.ambientGroundColor = new Color(0.2f, 0.2f, 0.2f);
    }
    
    private void CreateEnhancedLabels()
    {
        CreateFloatingLabel(_rackPosition, "BLOOD SAMPLE RACK\n(Click red tubes)", Color.white, 2.5f);
        CreateFloatingLabel(_workstationPosition, "WORKSTATION\n(Press SPACE)", Color.blue, 2.5f);
        CreateFloatingLabel(_scannerPosition, "SCANNER\n(Press S)", Color.cyan, 2.5f);
        CreateFloatingLabel(_storagePosition, "STORAGE\n(Drop here)", Color.green, 2.5f);
    }
    
    private void CreateFloatingLabel(Vector3 position, string text, Color color, float height)
    {
        GameObject labelObj = new GameObject($"{text.Split('\n')[0]}_Label");
        labelObj.transform.position = position + Vector3.up * height;
        
        // Create 3D text
        TextMesh textMesh = labelObj.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = 20;
        textMesh.color = color;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.characterSize = 0.1f;
        
        // Add outline effect
        GameObject outline = new GameObject("Outline");
        outline.transform.SetParent(labelObj.transform);
        outline.transform.localPosition = new Vector3(0.01f, -0.01f, 0.01f);
        outline.transform.localScale = Vector3.one;
        
        TextMesh outlineText = outline.AddComponent<TextMesh>();
        outlineText.text = text;
        outlineText.fontSize = 20;
        outlineText.color = Color.black;
        outlineText.anchor = TextAnchor.MiddleCenter;
        outlineText.alignment = TextAlignment.Center;
        outlineText.characterSize = 0.1f;
        
        // Make label always face camera
        labelObj.AddComponent<LookAtCamera>();
    }
    
    private void CreateBloodSampleSpawner()
    {
        // Create blood sample spawner GameObject
        GameObject spawnerObj = new GameObject("BloodSampleSpawner");
        BloodSampleSpawner spawner = spawnerObj.AddComponent<BloodSampleSpawner>();
        
        Debug.Log("🧪 Blood sample spawner created - tubes will appear on the rack!");
    }
    
    private void CreateWorkflowTester()
    {
        // Create workflow tester GameObject
        GameObject testerObj = new GameObject("WorkflowTester");
        WorkflowTester tester = testerObj.AddComponent<WorkflowTester>();
        
        Debug.Log("🧪 Workflow tester created - will validate drag and drop functionality!");
    }
    
    private void CreateVisibilityChecker()
    {
        GameObject checkerObject = new GameObject("SampleVisibilityChecker");
        SampleVisibilityChecker checker = checkerObject.AddComponent<SampleVisibilityChecker>();
        Debug.Log("👁️ Created sample visibility checker - monitors sample visibility every 2 seconds");
    }
    
    private void CreateLabEnvironment()
    {
        GameObject labEnvironment = new GameObject("LabEnvironment");
        LabEnvironmentBuilder labBuilder = labEnvironment.AddComponent<LabEnvironmentBuilder>();
        Debug.Log("🏥 Creating realistic lab environment with equipment and furniture...");
    }
    
    private void EnhanceStationsRealistic()
    {
        GameObject enhancerObject = new GameObject("RealisticStationEnhancer");
        RealisticStationEnhancer enhancer = enhancerObject.AddComponent<RealisticStationEnhancer>();
        Debug.Log("✨ Making blood samples, rack, scanner, and storage look realistic with proper details!");
    }
    
    private void AssignEnhancedReferences()
    {
        // Assign blood sample prefab to rack
        BloodSampleRack rack = _rackObject.GetComponent<BloodSampleRack>();
        if (rack != null)
        {
            var field = typeof(BloodSampleRack).GetField("_bloodSamplePrefab", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(rack, _bloodSamplePrefab.GetComponent<BloodSample>());
            }
        }
        
        // Assign camera to interaction manager
        InteractionManager interactionMgr = FindFirstObjectByType<InteractionManager>();
        if (interactionMgr != null)
        {
            var field = typeof(InteractionManager).GetField("_playerCamera", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(interactionMgr, Camera.main);
            }
            
            // Set interaction layer
            var layerField = typeof(InteractionManager).GetField("_interactionLayer", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (layerField != null)
            {
                LayerMask layerMask = 1 << 8;
                layerField.SetValue(interactionMgr, layerMask);
            }
        }
    }
    
    [ContextMenu("Enhanced Setup Now")]
    public void SetupNow()
    {
        StartCoroutine(EnhancedSetup());
    }
}

// Helper component to make labels face camera
public class LookAtCamera : MonoBehaviour
{
    private Camera _camera;
    
    private void Start()
    {
        _camera = Camera.main;
    }
    
    private void Update()
    {
        if (_camera != null)
        {
            transform.LookAt(_camera.transform);
            transform.Rotate(0, 180, 0); // Flip to face camera properly
        }
    }
}
