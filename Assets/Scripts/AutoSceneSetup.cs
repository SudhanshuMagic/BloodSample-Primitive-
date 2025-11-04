using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AutoSceneSetup : MonoBehaviour
{
    [Header("Auto Setup Configuration")]
    [SerializeField] private bool _setupOnStart = true;
    [SerializeField] private bool _useSimpleScripts = true;
    [SerializeField] private Material _bloodSampleMaterial;
    [SerializeField] private Material _stationMaterial;
    
    // Station positions
    private Vector3 _rackPosition = new Vector3(-4, 0, 0);
    private Vector3 _workstationPosition = new Vector3(-1, 0, 0);
    private Vector3 _scannerPosition = new Vector3(2, 0, 0);
    private Vector3 _storagePosition = new Vector3(5, 0, 0);
    
    // Created objects references
    private GameObject _bloodSamplePrefab;
    private GameObject _rackObject;
    private GameObject _workstationObject;
    private GameObject _scannerObject;
    private GameObject _storageObject;
    private GameObject _interactionManager;
    private GameObject _workflowManager;
    private Canvas _uiCanvas;
    
    private void Start()
    {
        if (_setupOnStart)
        {
            StartCoroutine(SetupScene());
        }
    }
    
    private IEnumerator SetupScene()
    {
        Debug.Log("Starting automatic scene setup...");
        
        // Step 1: Create materials
        CreateMaterials();
        yield return new WaitForSeconds(0.1f);
        
        // Step 2: Create blood sample prefab
        CreateBloodSamplePrefab();
        yield return new WaitForSeconds(0.1f);
        
        // Step 3: Create station objects
        CreateStationObjects();
        yield return new WaitForSeconds(0.1f);
        
        // Step 4: Create managers
        CreateManagers();
        yield return new WaitForSeconds(0.1f);
        
        // Step 5: Setup UI
        if (!_useSimpleScripts)
        {
            CreateUICanvas();
            yield return new WaitForSeconds(0.1f);
        }
        
        // Step 6: Configure camera
        SetupCamera();
        yield return new WaitForSeconds(0.1f);
        
        // Step 7: Assign references
        AssignReferences();
        yield return new WaitForSeconds(0.1f);
        
        // Step 8: Create environment
        CreateEnvironment();
        
        Debug.Log("Scene setup complete! Ready to simulate blood sample handling.");
        Debug.Log("Instructions:");
        Debug.Log("1. Click on red blood samples to pick them up");
        Debug.Log("2. Drag samples between stations");
        if (_useSimpleScripts)
        {
            Debug.Log("3. Press SPACE at workstation, S at scanner, N for next sample");
        }
        else
        {
            Debug.Log("3. Use station buttons to process and scan samples");
        }
    }
    
    private void CreateMaterials()
    {
        // Create blood sample material (red)
        if (_bloodSampleMaterial == null)
        {
            _bloodSampleMaterial = new Material(Shader.Find("Standard"));
            _bloodSampleMaterial.color = Color.red;
            _bloodSampleMaterial.name = "BloodSampleMaterial";
        }
        
        // Create station material (white/gray)
        if (_stationMaterial == null)
        {
            _stationMaterial = new Material(Shader.Find("Standard"));
            _stationMaterial.color = Color.gray;
            _stationMaterial.name = "StationMaterial";
        }
    }
    
    private void CreateBloodSamplePrefab()
    {
        // Create blood sample prefab
        _bloodSamplePrefab = CreateBloodSampleGameObject();
        _bloodSamplePrefab.name = "BloodSamplePrefab";
        _bloodSamplePrefab.SetActive(false); // Keep as template
    }
    
    private GameObject CreateBloodSampleGameObject()
    {
        GameObject sample = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sample.transform.localScale = new Vector3(0.1f, 0.3f, 0.1f);
        
        // Add Rigidbody
        Rigidbody rb = sample.AddComponent<Rigidbody>();
        rb.mass = 0.1f;
        
        // Add BloodSample script
        sample.AddComponent<BloodSample>();
        
        // Set material
        Renderer renderer = sample.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = _bloodSampleMaterial;
        }
        
        // Set layer to Interactable (create if doesn't exist)
        int interactableLayer = LayerMask.NameToLayer("Interactable");
        if (interactableLayer == -1)
        {
            interactableLayer = 8; // Use layer 8 if Interactable doesn't exist
        }
        sample.layer = interactableLayer;
        
        return sample;
    }
    
    private void CreateStationObjects()
    {
        // Create Blood Sample Rack
        _rackObject = CreateStationBase("BloodSampleRack", _rackPosition, new Vector3(2f, 0.2f, 0.5f));
        _rackObject.AddComponent<BloodSampleRack>();
        
        // Create Workstation
        _workstationObject = CreateStationBase("Workstation", _workstationPosition, new Vector3(1.5f, 0.8f, 1f));
        if (_useSimpleScripts)
        {
            _workstationObject.AddComponent<WorkstationSimple>();
        }
        else
        {
            _workstationObject.AddComponent<Workstation>();
        }
        
        // Create Scanner Station
        _scannerObject = CreateStationBase("ScannerStation", _scannerPosition, new Vector3(1f, 1.2f, 1f));
        if (_useSimpleScripts)
        {
            _scannerObject.AddComponent<ScannerStationSimple>();
        }
        else
        {
            _scannerObject.AddComponent<ScannerStation>();
        }
        
        // Create Storage Cabinet
        _storageObject = CreateStationBase("StorageCabinet", _storagePosition, new Vector3(1.8f, 1.5f, 0.8f));
        _storageObject.AddComponent<StorageCabinet>();
    }
    
    private GameObject CreateStationBase(string name, Vector3 position, Vector3 scale)
    {
        GameObject station = GameObject.CreatePrimitive(PrimitiveType.Cube);
        station.name = name;
        station.transform.position = position;
        station.transform.localScale = scale;
        
        // Add materials
        Renderer renderer = station.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = _stationMaterial;
        }
        
        // Ensure BoxCollider exists for drop zones
        BoxCollider collider = station.GetComponent<BoxCollider>();
        if (collider == null)
        {
            collider = station.AddComponent<BoxCollider>();
        }
        collider.isTrigger = true;
        
        return station;
    }
    
    private void CreateManagers()
    {
        // Create Interaction Manager
        _interactionManager = new GameObject("InteractionManager");
        _interactionManager.AddComponent<InteractionManager>();
        
        // Create Workflow Manager
        _workflowManager = new GameObject("WorkflowManager");
        if (_useSimpleScripts)
        {
            _workflowManager.AddComponent<WorkflowManagerSimple>();
        }
        else
        {
            _workflowManager.AddComponent<WorkflowManager>();
        }
    }
    
    private void CreateUICanvas()
    {
        // Create UI Canvas
        GameObject canvasObject = new GameObject("UI Canvas");
        _uiCanvas = canvasObject.AddComponent<Canvas>();
        _uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObject.AddComponent<GraphicRaycaster>();
        
        // Create EventSystem if it doesn't exist
        if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        
        // Create instruction text
        CreateInstructionText();
        
        // Create status text
        CreateStatusText();
        
        // Create station buttons
        CreateStationButtons();
    }
    
    private void CreateInstructionText()
    {
        GameObject textObject = new GameObject("InstructionText");
        textObject.transform.SetParent(_uiCanvas.transform, false);
        
        Text text = textObject.AddComponent<Text>();
        text.text = "Click on a blood sample from the rack to pick it up.";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 0.9f);
        rectTransform.anchorMax = new Vector2(1, 1f);
        rectTransform.offsetMin = new Vector2(10, -50);
        rectTransform.offsetMax = new Vector2(-10, -10);
    }
    
    private void CreateStatusText()
    {
        GameObject textObject = new GameObject("StatusText");
        textObject.transform.SetParent(_uiCanvas.transform, false);
        
        Text text = textObject.AddComponent<Text>();
        text.text = "Current Step: Pick From Rack";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.color = Color.yellow;
        text.alignment = TextAnchor.MiddleLeft;
        
        RectTransform rectTransform = textObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(0.5f, 0.1f);
        rectTransform.offsetMin = new Vector2(10, 10);
        rectTransform.offsetMax = new Vector2(-10, -10);
    }
    
    private void CreateStationButtons()
    {
        // Create process button for workstation
        CreateStationButton("ProcessButton", "Process Sample", new Vector2(0.7f, 0.3f), new Vector2(0.95f, 0.4f));
        
        // Create scan button for scanner
        CreateStationButton("ScanButton", "Scan Sample", new Vector2(0.7f, 0.15f), new Vector2(0.95f, 0.25f));
        
        // Create next button
        CreateStationButton("NextButton", "Next Sample", new Vector2(0.7f, 0f), new Vector2(0.95f, 0.1f));
    }
    
    private void CreateStationButton(string name, string buttonText, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(_uiCanvas.transform, false);
        
        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 1f, 0.8f);
        
        Button button = buttonObject.AddComponent<Button>();
        
        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        
        // Create button text
        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(buttonObject.transform, false);
        
        Text text = textObject.AddComponent<Text>();
        text.text = buttonText;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 16;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        
        button.targetGraphic = buttonImage;
        buttonObject.SetActive(false); // Will be activated by stations when needed
    }
    
    private void SetupCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(0, 8, -5);
            mainCamera.transform.rotation = Quaternion.Euler(45, 0, 0);
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.1f, 0.1f, 0.2f);
        }
    }
    
    private void AssignReferences()
    {
        // Assign blood sample prefab to rack
        BloodSampleRack rack = _rackObject.GetComponent<BloodSampleRack>();
        if (rack != null)
        {
            // Use reflection to set the private field
            var field = typeof(BloodSampleRack).GetField("_bloodSamplePrefab", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(rack, _bloodSamplePrefab.GetComponent<BloodSample>());
            }
        }
        
        // Assign camera to interaction manager
        InteractionManager interactionMgr = _interactionManager.GetComponent<InteractionManager>();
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
                LayerMask layerMask = 1 << 8; // Layer 8
                layerField.SetValue(interactionMgr, layerMask);
            }
        }
        
        // Assign UI elements to workflow manager (if using full UI)
        if (!_useSimpleScripts && _uiCanvas != null)
        {
            WorkflowManager workflowMgr = _workflowManager.GetComponent<WorkflowManager>();
            if (workflowMgr != null)
            {
                Text instructionText = _uiCanvas.transform.Find("InstructionText")?.GetComponent<Text>();
                Text statusText = _uiCanvas.transform.Find("StatusText")?.GetComponent<Text>();
                Button nextButton = _uiCanvas.transform.Find("NextButton")?.GetComponent<Button>();
                
                var instructionField = typeof(WorkflowManager).GetField("_instructionText", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (instructionField != null) instructionField.SetValue(workflowMgr, instructionText);
                
                var statusField = typeof(WorkflowManager).GetField("_statusText", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (statusField != null) statusField.SetValue(workflowMgr, statusText);
                
                var buttonField = typeof(WorkflowManager).GetField("_nextStepButton", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (buttonField != null) buttonField.SetValue(workflowMgr, nextButton);
            }
        }
    }
    
    private void CreateEnvironment()
    {
        // Create floor
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0, -0.5f, 0);
        floor.transform.localScale = new Vector3(2, 1, 2);
        
        Renderer floorRenderer = floor.GetComponent<Renderer>();
        if (floorRenderer != null)
        {
            Material floorMaterial = new Material(Shader.Find("Standard"));
            floorMaterial.color = new Color(0.8f, 0.8f, 0.9f);
            floorRenderer.material = floorMaterial;
        }
        
        // Create lighting
        GameObject light = new GameObject("Directional Light");
        Light lightComponent = light.AddComponent<Light>();
        lightComponent.type = LightType.Directional;
        lightComponent.color = Color.white;
        lightComponent.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(45, 45, 0);
        
        // Add station labels
        CreateStationLabel(_rackPosition, "BLOOD SAMPLE RACK");
        CreateStationLabel(_workstationPosition, "WORKSTATION");
        CreateStationLabel(_scannerPosition, "SCANNER");
        CreateStationLabel(_storagePosition, "STORAGE");
    }
    
    private void CreateStationLabel(Vector3 position, string text)
    {
        GameObject labelCanvas = new GameObject($"{text}_Label");
        labelCanvas.transform.position = position + Vector3.up * 2;
        labelCanvas.transform.LookAt(Camera.main.transform);
        
        Canvas canvas = labelCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        
        CanvasScaler scaler = labelCanvas.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 100;
        
        RectTransform canvasRect = labelCanvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2, 0.5f);
        
        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(labelCanvas.transform, false);
        
        Text labelText = textObject.AddComponent<Text>();
        labelText.text = text;
        labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        labelText.fontSize = 24;
        labelText.color = Color.black;
        labelText.alignment = TextAnchor.MiddleCenter;
        
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }
    
    [ContextMenu("Setup Scene Now")]
    public void SetupSceneManually()
    {
        StartCoroutine(SetupScene());
    }
    
    [ContextMenu("Clear Scene")]
    public void ClearScene()
    {
        // Clean up created objects for re-setup
        if (_rackObject != null) DestroyImmediate(_rackObject);
        if (_workstationObject != null) DestroyImmediate(_workstationObject);
        if (_scannerObject != null) DestroyImmediate(_scannerObject);
        if (_storageObject != null) DestroyImmediate(_storageObject);
        if (_interactionManager != null) DestroyImmediate(_interactionManager);
        if (_workflowManager != null) DestroyImmediate(_workflowManager);
        if (_uiCanvas != null) DestroyImmediate(_uiCanvas.gameObject);
        
        Debug.Log("Scene cleared. Ready for new setup.");
    }
}
