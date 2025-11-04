using UnityEngine;
using System.Collections;

public class LabEnvironmentBuilder : MonoBehaviour
{
    // Lab Room Components
    private GameObject _floor;
    private GameObject _ceiling;
    private GameObject[] _walls = new GameObject[4];
    private GameObject[] _windows = new GameObject[2];
    
    // Lab Furniture
    private GameObject[] _labTables = new GameObject[3];
    private GameObject[] _chairs = new GameObject[4];
    private GameObject[] _cabinets = new GameObject[3];
    private GameObject _sinkStation;
    
    // Lab Equipment
    private GameObject _microscope;
    private GameObject _centrifuge;
    private GameObject _incubator;
    private GameObject _refrigerator;
    private GameObject _computer;
    private GameObject _monitor;
    
    // Decorative Elements
    private GameObject _biohazardBin;
    private GameObject _sharpsContainer;
    private GameObject _firstAidKit;
    private GameObject _whiteBoard;
    
    // Lighting
    private GameObject[] _ceilingLights = new GameObject[4];
    private GameObject _ambientLight;
    
    // Materials
    private Material _floorMaterial;
    private Material _wallMaterial;
    private Material _ceilingMaterial;
    private Material _glassMaterial;
    private Material _metalMaterial;
    private Material _plasticMaterial;
    
    private void Start()
    {
        StartCoroutine(BuildLabEnvironment());
    }
    
    private IEnumerator BuildLabEnvironment()
    {
        Debug.Log("🏥 Building realistic lab environment...");
        
        CreateLabMaterials();
        yield return new WaitForSeconds(0.1f);
        
        BuildLabRoom();
        yield return new WaitForSeconds(0.1f);
        
        CreateLabFurniture();
        yield return new WaitForSeconds(0.1f);
        
        CreateLabEquipment();
        yield return new WaitForSeconds(0.1f);
        
        CreateDecorativeElements();
        yield return new WaitForSeconds(0.1f);
        
        SetupLabLighting();
        yield return new WaitForSeconds(0.1f);
        
        RepositionWorkflowStations();
        
        AdjustCameraPosition();
        
        Debug.Log("✅ Realistic lab environment complete!");
        Debug.Log("🧪 Blood sample workflow remains fully functional!");
        Debug.Log("🏥 Lab includes: microscope, centrifuge, incubator, refrigerator, computer, and more!");
        Debug.Log("🌟 Atmosphere: Clean white floors, professional lighting, windows, and lab furniture!");
    }
    
    private void CreateLabMaterials()
    {
        // Floor - Clean white/light gray tiles
        _floorMaterial = new Material(Shader.Find("Standard"));
        _floorMaterial.color = new Color(0.95f, 0.95f, 0.95f);
        _floorMaterial.SetFloat("_Glossiness", 0.8f);
        _floorMaterial.SetFloat("_Metallic", 0.1f);
        
        // Walls - Clean white/light blue
        _wallMaterial = new Material(Shader.Find("Standard"));
        _wallMaterial.color = new Color(0.9f, 0.95f, 1f);
        _wallMaterial.SetFloat("_Glossiness", 0.3f);
        
        // Ceiling - White
        _ceilingMaterial = new Material(Shader.Find("Standard"));
        _ceilingMaterial.color = Color.white;
        _ceilingMaterial.SetFloat("_Glossiness", 0.2f);
        
        // Glass - Transparent
        _glassMaterial = new Material(Shader.Find("Standard"));
        _glassMaterial.color = new Color(0.8f, 0.9f, 1f, 0.3f);
        _glassMaterial.SetFloat("_Mode", 3); // Transparent
        _glassMaterial.SetFloat("_Glossiness", 0.9f);
        
        // Metal - Stainless steel
        _metalMaterial = new Material(Shader.Find("Standard"));
        _metalMaterial.color = new Color(0.8f, 0.8f, 0.85f);
        _metalMaterial.SetFloat("_Metallic", 0.9f);
        _metalMaterial.SetFloat("_Glossiness", 0.9f);
        
        // Plastic - White/light gray
        _plasticMaterial = new Material(Shader.Find("Standard"));
        _plasticMaterial.color = new Color(0.9f, 0.9f, 0.9f);
        _plasticMaterial.SetFloat("_Glossiness", 0.5f);
    }
    
    private void BuildLabRoom()
    {
        // Create floor (larger area for lab)
        _floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _floor.name = "LabFloor";
        _floor.transform.position = new Vector3(0, -1f, 0);
        _floor.transform.localScale = new Vector3(30, 0.2f, 20);
        _floor.GetComponent<Renderer>().material = _floorMaterial;
        
        // Create ceiling
        _ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _ceiling.name = "LabCeiling";
        _ceiling.transform.position = new Vector3(0, 4f, 0);
        _ceiling.transform.localScale = new Vector3(30, 0.2f, 20);
        _ceiling.GetComponent<Renderer>().material = _ceilingMaterial;
        
        // Create walls
        // Back wall
        _walls[0] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _walls[0].name = "BackWall";
        _walls[0].transform.position = new Vector3(0, 1.5f, -10);
        _walls[0].transform.localScale = new Vector3(30, 5, 0.2f);
        _walls[0].GetComponent<Renderer>().material = _wallMaterial;
        
        // Front wall (with windows)
        _walls[1] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _walls[1].name = "FrontWall";
        _walls[1].transform.position = new Vector3(0, 1.5f, 10);
        _walls[1].transform.localScale = new Vector3(30, 5, 0.2f);
        _walls[1].GetComponent<Renderer>().material = _wallMaterial;
        
        // Left wall
        _walls[2] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _walls[2].name = "LeftWall";
        _walls[2].transform.position = new Vector3(-15, 1.5f, 0);
        _walls[2].transform.localScale = new Vector3(0.2f, 5, 20);
        _walls[2].GetComponent<Renderer>().material = _wallMaterial;
        
        // Right wall
        _walls[3] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _walls[3].name = "RightWall";
        _walls[3].transform.position = new Vector3(15, 1.5f, 0);
        _walls[3].transform.localScale = new Vector3(0.2f, 5, 20);
        _walls[3].GetComponent<Renderer>().material = _wallMaterial;
        
        // Add windows
        CreateWindows();
    }
    
    private void CreateWindows()
    {
        // Window 1
        _windows[0] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _windows[0].name = "Window1";
        _windows[0].transform.position = new Vector3(-6, 1.5f, 9.9f);
        _windows[0].transform.localScale = new Vector3(3, 2, 0.1f);
        _windows[0].GetComponent<Renderer>().material = _glassMaterial;
        
        // Window 2
        _windows[1] = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _windows[1].name = "Window2";
        _windows[1].transform.position = new Vector3(6, 1.5f, 9.9f);
        _windows[1].transform.localScale = new Vector3(3, 2, 0.1f);
        _windows[1].GetComponent<Renderer>().material = _glassMaterial;
    }
    
    private void CreateLabFurniture()
    {
        // Create main work table
        GameObject mainTable = CreateLabTable("MainWorkTable", 
            new Vector3(0, 0, 0), new Vector3(5, 0.8f, 2.5f));
        
        // Create additional lab tables
        for (int i = 0; i < 3; i++)
        {
            _labTables[i] = CreateLabTable($"LabTable_{i+1}", 
                new Vector3(-8 + (i * 6), 0, 5), 
                new Vector3(3, 0.8f, 2));
        }
        
        // Create chairs
        for (int i = 0; i < 4; i++)
        {
            _chairs[i] = CreateChair($"Chair_{i+1}", 
                new Vector3(-9 + (i * 6), 0, 7));
        }
        
        // Create storage cabinets
        for (int i = 0; i < 3; i++)
        {
            _cabinets[i] = CreateCabinet($"LabCabinet_{i+1}", 
                new Vector3(-12 + (i * 8), 0.5f, -8));
        }
        
        // Create sink station
        _sinkStation = CreateSinkStation(new Vector3(12, 0, -5));
    }
    
    private GameObject CreateLabTable(string name, Vector3 position, Vector3 scale)
    {
        GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cube);
        table.name = name;
        table.transform.position = position;
        table.transform.localScale = scale;
        table.GetComponent<Renderer>().material = _metalMaterial;
        
        // Add table top
        GameObject tableTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tableTop.name = name + "_Top";
        tableTop.transform.parent = table.transform;
        tableTop.transform.localPosition = new Vector3(0, 0.55f, 0);
        tableTop.transform.localScale = new Vector3(1.1f, 0.1f, 1.1f);
        tableTop.GetComponent<Renderer>().material = _plasticMaterial;
        
        return table;
    }
    
    private GameObject CreateChair(string name, Vector3 position)
    {
        GameObject chair = new GameObject(name);
        chair.transform.position = position;
        
        // Chair seat
        GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = "Seat";
        seat.transform.parent = chair.transform;
        seat.transform.localPosition = new Vector3(0, 0.4f, 0);
        seat.transform.localScale = new Vector3(0.4f, 0.05f, 0.4f);
        seat.GetComponent<Renderer>().material = _plasticMaterial;
        
        // Chair back
        GameObject back = GameObject.CreatePrimitive(PrimitiveType.Cube);
        back.name = "Back";
        back.transform.parent = chair.transform;
        back.transform.localPosition = new Vector3(0, 0.6f, -0.15f);
        back.transform.localScale = new Vector3(0.4f, 0.4f, 0.05f);
        back.GetComponent<Renderer>().material = _plasticMaterial;
        
        // Chair legs (simplified)
        GameObject legs = GameObject.CreatePrimitive(PrimitiveType.Cube);
        legs.name = "Legs";
        legs.transform.parent = chair.transform;
        legs.transform.localPosition = new Vector3(0, 0.2f, 0);
        legs.transform.localScale = new Vector3(0.35f, 0.4f, 0.35f);
        legs.GetComponent<Renderer>().material = _metalMaterial;
        
        return chair;
    }
    
    private GameObject CreateCabinet(string name, Vector3 position)
    {
        GameObject cabinet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabinet.name = name;
        cabinet.transform.position = position;
        cabinet.transform.localScale = new Vector3(2, 1.5f, 0.8f);
        cabinet.GetComponent<Renderer>().material = _metalMaterial;
        
        // Add glass door
        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = name + "_Door";
        door.transform.parent = cabinet.transform;
        door.transform.localPosition = new Vector3(0, 0, 0.51f);
        door.transform.localScale = new Vector3(0.9f, 0.9f, 0.02f);
        door.GetComponent<Renderer>().material = _glassMaterial;
        
        return cabinet;
    }
    
    private GameObject CreateSinkStation(Vector3 position)
    {
        GameObject sink = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sink.name = "SinkStation";
        sink.transform.position = position;
        sink.transform.localScale = new Vector3(1.5f, 0.8f, 1f);
        sink.GetComponent<Renderer>().material = _metalMaterial;
        
        // Faucet
        GameObject faucet = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        faucet.name = "Faucet";
        faucet.transform.parent = sink.transform;
        faucet.transform.localPosition = new Vector3(0, 0.7f, -0.3f);
        faucet.transform.localScale = new Vector3(0.05f, 0.3f, 0.05f);
        faucet.transform.rotation = Quaternion.Euler(45, 0, 0);
        faucet.GetComponent<Renderer>().material = _metalMaterial;
        
        return sink;
    }
    
    private void CreateLabEquipment()
    {
        // Microscope
        _microscope = CreateMicroscope(new Vector3(-8, 0.9f, 5));
        
        // Centrifuge
        _centrifuge = CreateCentrifuge(new Vector3(-2, 0.9f, 5));
        
        // Incubator
        _incubator = CreateIncubator(new Vector3(10, 0, 5));
        
        // Refrigerator
        _refrigerator = CreateRefrigerator(new Vector3(12, 0, 2));
        
        // Computer setup
        CreateComputerSetup(new Vector3(4, 0.9f, 5));
    }
    
    private GameObject CreateMicroscope(Vector3 position)
    {
        GameObject microscope = new GameObject("Microscope");
        microscope.transform.position = position;
        
        GameObject mBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mBase.name = "Base";
        mBase.transform.parent = microscope.transform;
        mBase.transform.localPosition = Vector3.zero;
        mBase.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
        mBase.GetComponent<Renderer>().material = _metalMaterial;
        
        GameObject stand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stand.name = "Stand";
        stand.transform.parent = microscope.transform;
        stand.transform.localPosition = new Vector3(0, 0.15f, -0.05f);
        stand.transform.localScale = new Vector3(0.05f, 0.15f, 0.05f);
        stand.GetComponent<Renderer>().material = _metalMaterial;
        
        GameObject eyepiece = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        eyepiece.name = "Eyepiece";
        eyepiece.transform.parent = microscope.transform;
        eyepiece.transform.localPosition = new Vector3(0, 0.3f, 0);
        eyepiece.transform.localScale = new Vector3(0.08f, 0.1f, 0.08f);
        eyepiece.transform.rotation = Quaternion.Euler(30, 0, 0);
        eyepiece.GetComponent<Renderer>().material = _plasticMaterial;
        
        return microscope;
    }
    
    private GameObject CreateCentrifuge(Vector3 position)
    {
        GameObject centrifuge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        centrifuge.name = "Centrifuge";
        centrifuge.transform.position = position;
        centrifuge.transform.localScale = new Vector3(0.6f, 0.3f, 0.6f);
        centrifuge.GetComponent<Renderer>().material = _plasticMaterial;
        
        GameObject lid = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        lid.name = "Lid";
        lid.transform.parent = centrifuge.transform;
        lid.transform.localPosition = new Vector3(0, 0.35f, 0);
        lid.transform.localScale = new Vector3(1.1f, 0.1f, 1.1f);
        lid.GetComponent<Renderer>().material = _metalMaterial;
        
        return centrifuge;
    }
    
    private GameObject CreateIncubator(Vector3 position)
    {
        GameObject incubator = GameObject.CreatePrimitive(PrimitiveType.Cube);
        incubator.name = "Incubator";
        incubator.transform.position = position;
        incubator.transform.localScale = new Vector3(1.5f, 2f, 1f);
        incubator.GetComponent<Renderer>().material = _metalMaterial;
        
        GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
        door.name = "Door";
        door.transform.parent = incubator.transform;
        door.transform.localPosition = new Vector3(0, 0, 0.51f);
        door.transform.localScale = new Vector3(0.8f, 0.9f, 0.02f);
        door.GetComponent<Renderer>().material = _glassMaterial;
        
        return incubator;
    }
    
    private GameObject CreateRefrigerator(Vector3 position)
    {
        GameObject fridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fridge.name = "Refrigerator";
        fridge.transform.position = position;
        fridge.transform.localScale = new Vector3(1.2f, 2.5f, 1f);
        fridge.GetComponent<Renderer>().material = _metalMaterial;
        
        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        handle.name = "Handle";
        handle.transform.parent = fridge.transform;
        handle.transform.localPosition = new Vector3(-0.4f, 0.2f, 0.55f);
        handle.transform.localScale = new Vector3(0.03f, 0.3f, 0.03f);
        handle.GetComponent<Renderer>().material = _metalMaterial;
        
        return fridge;
    }
    
    private void CreateComputerSetup(Vector3 position)
    {
        _computer = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _computer.name = "Computer";
        _computer.transform.position = position + new Vector3(0.5f, -0.3f, 0);
        _computer.transform.localScale = new Vector3(0.2f, 0.4f, 0.4f);
        _computer.GetComponent<Renderer>().material = _plasticMaterial;
        
        _monitor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        _monitor.name = "Monitor";
        _monitor.transform.position = position;
        _monitor.transform.localScale = new Vector3(0.6f, 0.4f, 0.05f);
        _monitor.GetComponent<Renderer>().material = _plasticMaterial;
        
        GameObject keyboard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        keyboard.name = "Keyboard";
        keyboard.transform.position = position + new Vector3(0, -0.05f, 0.3f);
        keyboard.transform.localScale = new Vector3(0.4f, 0.02f, 0.15f);
        keyboard.GetComponent<Renderer>().material = _plasticMaterial;
    }
    
    private void CreateDecorativeElements()
    {
        // Biohazard bin
        _biohazardBin = CreateBiohazardBin(new Vector3(-12, 0, 0));
        
        // Sharps container
        _sharpsContainer = CreateSharpsContainer(new Vector3(-12, 0.9f, -2));
        
        // First aid kit
        _firstAidKit = CreateFirstAidKit(new Vector3(13, 1.5f, -8));
        
        // Whiteboard
        _whiteBoard = CreateWhiteboard(new Vector3(-5, 1.5f, -9.8f));
    }
    
    private GameObject CreateBiohazardBin(Vector3 position)
    {
        GameObject bin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bin.name = "BiohazardBin";
        bin.transform.position = position;
        bin.transform.localScale = new Vector3(0.4f, 0.6f, 0.4f);
        Renderer binRenderer = bin.GetComponent<Renderer>();
        binRenderer.material = new Material(Shader.Find("Standard"));
        binRenderer.material.color = Color.yellow;
        
        return bin;
    }
    
    private GameObject CreateSharpsContainer(Vector3 position)
    {
        GameObject container = GameObject.CreatePrimitive(PrimitiveType.Cube);
        container.name = "SharpsContainer";
        container.transform.position = position;
        container.transform.localScale = new Vector3(0.25f, 0.3f, 0.25f);
        Renderer renderer = container.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = Color.red;
        
        return container;
    }
    
    private GameObject CreateFirstAidKit(Vector3 position)
    {
        GameObject kit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kit.name = "FirstAidKit";
        kit.transform.position = position;
        kit.transform.localScale = new Vector3(0.4f, 0.3f, 0.1f);
        Renderer renderer = kit.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(1f, 0.2f, 0.2f);
        
        GameObject cross = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cross.name = "Cross";
        cross.transform.parent = kit.transform;
        cross.transform.localPosition = new Vector3(0, 0, 0.51f);
        cross.transform.localScale = new Vector3(0.5f, 0.1f, 0.02f);
        Renderer crossRenderer = cross.GetComponent<Renderer>();
        crossRenderer.material = new Material(Shader.Find("Standard"));
        crossRenderer.material.color = Color.white;
        
        return kit;
    }
    
    private GameObject CreateWhiteboard(Vector3 position)
    {
        GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Whiteboard";
        board.transform.position = position;
        board.transform.localScale = new Vector3(3, 1.5f, 0.1f);
        Renderer renderer = board.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = Color.white;
        renderer.material.SetFloat("_Glossiness", 0.8f);
        
        return board;
    }
    
    private void SetupLabLighting()
    {
        // Ambient light
        _ambientLight = new GameObject("AmbientLight");
        Light ambient = _ambientLight.AddComponent<Light>();
        ambient.type = LightType.Directional;
        ambient.intensity = 0.5f;
        ambient.color = new Color(1f, 0.95f, 0.9f);
        _ambientLight.transform.rotation = Quaternion.Euler(45, -30, 0);
        
        // Ceiling lights
        for (int i = 0; i < 4; i++)
        {
            _ceilingLights[i] = new GameObject($"CeilingLight_{i+1}");
            Light light = _ceilingLights[i].AddComponent<Light>();
            light.type = LightType.Point;
            light.intensity = 1.5f;
            light.range = 8f;
            light.color = Color.white;
            _ceilingLights[i].transform.position = new Vector3(
                -10 + (i * 6.5f), 3.5f, 0
            );
        }
        
        // Adjust rendering settings
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.9f, 0.9f, 0.9f);
    }
    
    private void RepositionWorkflowStations()
    {
        Debug.Log("📍 Repositioning workflow stations for lab environment...");
        
        // Find existing workflow stations
        BloodSampleRack rack = FindFirstObjectByType<BloodSampleRack>();
        WorkstationSimple workstation = FindFirstObjectByType<WorkstationSimple>();
        ScannerStationSimple scanner = FindFirstObjectByType<ScannerStationSimple>();
        StorageCabinet storage = FindFirstObjectByType<StorageCabinet>();
        
        // Position them with proper spacing on the main work table
        // Increased spacing between stations for better visibility
        if (rack != null)
            rack.transform.position = new Vector3(-6, 0.9f, 0);
        
        if (workstation != null)
            workstation.transform.position = new Vector3(-2, 0.9f, 0);
        
        if (scanner != null)
            scanner.transform.position = new Vector3(2, 0.9f, 0);
        
        if (storage != null)
            storage.transform.position = new Vector3(6, 0.9f, 0);
        
        Debug.Log("✅ Workflow stations positioned with proper spacing!");
        Debug.Log("🧪 Blood sample workflow is ready to use in the realistic lab!");
    }
    
    private void AdjustCameraPosition()
    {
        // Find main camera
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            // Position camera for a good overview of the lab and workflow stations
            mainCamera.transform.position = new Vector3(0, 4, 6);
            mainCamera.transform.rotation = Quaternion.Euler(25, 180, 0);
            Debug.Log("📸 Camera positioned for optimal lab view!");
        }
        
        // Adjust camera controller if it exists
        CameraController cameraController = FindFirstObjectByType<CameraController>();
        if (cameraController != null)
        {
            cameraController.transform.position = new Vector3(0, 4, 6);
            Debug.Log("🎥 Camera controller positioned for lab exploration!");
        }
    }
}
