using UnityEngine;
using System.Collections;

public class RealisticStationEnhancer : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(EnhanceStationsDelayed());
    }
    
    private IEnumerator EnhanceStationsDelayed()
    {
        // Wait for blood samples to be created
        yield return new WaitForSeconds(0.5f);
        
        EnhanceBloodSamples();
        EnhanceBloodSampleRack();
        EnhanceScannerStation();
        EnhanceStorageCabinet();
        EnhanceWorkstation();
        
        Debug.Log("✅ All stations and blood samples enhanced with realistic appearance!");
    }
    
    private void EnhanceBloodSamples()
    {
        // Find all blood samples and make them look more realistic
        BloodSample[] samples = FindObjectsByType<BloodSample>(FindObjectsSortMode.None);
        foreach (var sample in samples)
        {
            // Add test tube cap
            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cap.name = "TubeCap";
            cap.transform.parent = sample.transform;
            cap.transform.localPosition = new Vector3(0, 0.52f, 0);
            cap.transform.localScale = new Vector3(1.2f, 0.1f, 1.2f);
            
            // Remove collider from cap to avoid interference
            Collider capCollider = cap.GetComponent<Collider>();
            if (capCollider != null) Destroy(capCollider);
            
            // Make cap darker red/rubber material
            Renderer capRenderer = cap.GetComponent<Renderer>();
            Material capMaterial = new Material(Shader.Find("Standard"));
            capMaterial.color = new Color(0.5f, 0.1f, 0.1f);
            capMaterial.SetFloat("_Glossiness", 0.3f);
            capRenderer.material = capMaterial;
            
            // Add label to test tube
            GameObject label = GameObject.CreatePrimitive(PrimitiveType.Quad);
            label.name = "Label";
            label.transform.parent = sample.transform;
            label.transform.localPosition = new Vector3(0, 0, 0.51f);
            label.transform.localScale = new Vector3(0.8f, 0.5f, 1);
            label.transform.localRotation = Quaternion.identity;
            
            // Remove collider from label
            Collider labelCollider = label.GetComponent<Collider>();
            if (labelCollider != null) Destroy(labelCollider);
            
            // White label material
            Renderer labelRenderer = label.GetComponent<Renderer>();
            Material labelMaterial = new Material(Shader.Find("Standard"));
            labelMaterial.color = Color.white;
            labelRenderer.material = labelMaterial;
            
            // Make the blood sample tube slightly transparent
            Renderer sampleRenderer = sample.GetComponent<Renderer>();
            if (sampleRenderer != null && sampleRenderer.material != null)
            {
                Color currentColor = sampleRenderer.material.color;
                currentColor.a = 0.9f; // Slightly transparent
                sampleRenderer.material.color = currentColor;
                sampleRenderer.material.SetFloat("_Mode", 3); // Transparent mode
            }
        }
        
        Debug.Log($"🧪 Enhanced {samples.Length} blood sample tubes with caps and labels");
    }
    
    private void EnhanceBloodSampleRack()
    {
        BloodSampleRack rack = FindFirstObjectByType<BloodSampleRack>();
        if (rack != null)
        {
            // Make rack look like a proper test tube rack with holes
            GameObject rackObject = rack.gameObject;
            
            // Create rack holes/slots
            for (int i = 0; i < 5; i++)
            {
                GameObject hole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hole.name = $"RackHole_{i}";
                hole.transform.parent = rackObject.transform;
                hole.transform.localPosition = new Vector3((i - 2) * 0.4f, 0.3f, 0);
                hole.transform.localScale = new Vector3(0.3f, 0.6f, 0.3f);
                
                // Dark gray/black material for holes
                Renderer holeRenderer = hole.GetComponent<Renderer>();
                Material holeMaterial = new Material(Shader.Find("Standard"));
                holeMaterial.color = new Color(0.2f, 0.2f, 0.2f);
                holeRenderer.material = holeMaterial;
            }
            
            // Change rack material to look more realistic (plastic rack)
            Renderer rackRenderer = rackObject.GetComponent<Renderer>();
            if (rackRenderer != null)
            {
                Material rackMaterial = new Material(Shader.Find("Standard"));
                rackMaterial.color = new Color(0.4f, 0.4f, 0.45f); // Gray plastic
                rackMaterial.SetFloat("_Glossiness", 0.4f);
                rackRenderer.material = rackMaterial;
            }
            
            Debug.Log("🔬 Enhanced blood sample rack with realistic holes");
        }
    }
    
    private void EnhanceScannerStation()
    {
        ScannerStationSimple scanner = FindFirstObjectByType<ScannerStationSimple>();
        if (scanner != null)
        {
            GameObject scannerObject = scanner.gameObject;
            
            // Add scanner display screen
            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = "ScannerScreen";
            screen.transform.parent = scannerObject.transform;
            screen.transform.localPosition = new Vector3(0, 0.6f, 0.4f);
            screen.transform.localScale = new Vector3(0.6f, 0.4f, 0.05f);
            screen.transform.localRotation = Quaternion.Euler(-15, 0, 0);
            
            // Dark screen material
            Renderer screenRenderer = screen.GetComponent<Renderer>();
            Material screenMaterial = new Material(Shader.Find("Standard"));
            screenMaterial.color = new Color(0.05f, 0.05f, 0.1f);
            screenMaterial.SetFloat("_Glossiness", 0.9f);
            screenMaterial.SetFloat("_Metallic", 0.8f);
            screenRenderer.material = screenMaterial;
            
            // Add scanner base detail
            GameObject scannerBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
            scannerBase.name = "ScannerBase";
            scannerBase.transform.parent = scannerObject.transform;
            scannerBase.transform.localPosition = new Vector3(0, -0.4f, 0);
            scannerBase.transform.localScale = new Vector3(1.2f, 0.2f, 1.2f);
            
            // Metallic base
            Renderer baseRenderer = scannerBase.GetComponent<Renderer>();
            Material baseMaterial = new Material(Shader.Find("Standard"));
            baseMaterial.color = new Color(0.3f, 0.3f, 0.35f);
            baseMaterial.SetFloat("_Metallic", 0.9f);
            baseMaterial.SetFloat("_Glossiness", 0.9f);
            baseRenderer.material = baseMaterial;
            
            // Add sample holder slot
            GameObject holder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            holder.name = "SampleHolder";
            holder.transform.parent = scannerObject.transform;
            holder.transform.localPosition = new Vector3(0, 0.51f, 0);
            holder.transform.localScale = new Vector3(0.25f, 0.05f, 0.25f);
            
            // Black holder material
            Renderer holderRenderer = holder.GetComponent<Renderer>();
            Material holderMaterial = new Material(Shader.Find("Standard"));
            holderMaterial.color = Color.black;
            holderRenderer.material = holderMaterial;
            
            Debug.Log("📡 Enhanced scanner station with screen and sample holder");
        }
    }
    
    private void EnhanceStorageCabinet()
    {
        StorageCabinet storage = FindFirstObjectByType<StorageCabinet>();
        if (storage != null)
        {
            GameObject storageObject = storage.gameObject;
            
            // Add storage door with glass
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "StorageDoor";
            door.transform.parent = storageObject.transform;
            door.transform.localPosition = new Vector3(0, 0, 0.51f);
            door.transform.localScale = new Vector3(0.9f, 0.9f, 0.02f);
            
            // Glass door material
            Renderer doorRenderer = door.GetComponent<Renderer>();
            Material doorMaterial = new Material(Shader.Find("Standard"));
            doorMaterial.color = new Color(0.8f, 0.9f, 1f, 0.3f);
            doorMaterial.SetFloat("_Mode", 3); // Transparent
            doorMaterial.SetFloat("_Glossiness", 0.9f);
            doorRenderer.material = doorMaterial;
            
            // Add handle
            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            handle.name = "Handle";
            handle.transform.parent = storageObject.transform;
            handle.transform.localPosition = new Vector3(-0.4f, 0, 0.53f);
            handle.transform.localScale = new Vector3(0.03f, 0.2f, 0.03f);
            
            // Chrome handle
            Renderer handleRenderer = handle.GetComponent<Renderer>();
            Material handleMaterial = new Material(Shader.Find("Standard"));
            handleMaterial.color = new Color(0.9f, 0.9f, 0.9f);
            handleMaterial.SetFloat("_Metallic", 0.95f);
            handleMaterial.SetFloat("_Glossiness", 0.95f);
            handleRenderer.material = handleMaterial;
            
            // Add internal shelves
            for (int i = 0; i < 3; i++)
            {
                GameObject shelf = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shelf.name = $"Shelf_{i}";
                shelf.transform.parent = storageObject.transform;
                shelf.transform.localPosition = new Vector3(0, -0.3f + (i * 0.3f), 0);
                shelf.transform.localScale = new Vector3(0.85f, 0.02f, 0.75f);
                
                // Metal shelf material
                Renderer shelfRenderer = shelf.GetComponent<Renderer>();
                Material shelfMaterial = new Material(Shader.Find("Standard"));
                shelfMaterial.color = new Color(0.7f, 0.7f, 0.7f);
                shelfMaterial.SetFloat("_Metallic", 0.8f);
                shelfRenderer.material = shelfMaterial;
            }
            
            Debug.Log("🗄️ Enhanced storage cabinet with glass door and shelves");
        }
    }
    
    private void EnhanceWorkstation()
    {
        WorkstationSimple workstation = FindFirstObjectByType<WorkstationSimple>();
        if (workstation != null)
        {
            GameObject workstationObject = workstation.gameObject;
            
            // Add workstation surface detail
            GameObject surface = GameObject.CreatePrimitive(PrimitiveType.Cube);
            surface.name = "WorkSurface";
            surface.transform.parent = workstationObject.transform;
            surface.transform.localPosition = new Vector3(0, 0.51f, 0);
            surface.transform.localScale = new Vector3(1.1f, 0.02f, 1.1f);
            
            // White work surface
            Renderer surfaceRenderer = surface.GetComponent<Renderer>();
            Material surfaceMaterial = new Material(Shader.Find("Standard"));
            surfaceMaterial.color = new Color(0.95f, 0.95f, 1f);
            surfaceMaterial.SetFloat("_Glossiness", 0.7f);
            surfaceRenderer.material = surfaceMaterial;
            
            // Add control panel
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "ControlPanel";
            panel.transform.parent = workstationObject.transform;
            panel.transform.localPosition = new Vector3(0, 0.3f, 0.51f);
            panel.transform.localScale = new Vector3(0.4f, 0.2f, 0.02f);
            
            // Dark panel material
            Renderer panelRenderer = panel.GetComponent<Renderer>();
            Material panelMaterial = new Material(Shader.Find("Standard"));
            panelMaterial.color = new Color(0.1f, 0.1f, 0.15f);
            panelMaterial.SetFloat("_Glossiness", 0.8f);
            panelRenderer.material = panelMaterial;
            
            // Add status indicator light
            GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            indicator.name = "StatusLight";
            indicator.transform.parent = workstationObject.transform;
            indicator.transform.localPosition = new Vector3(0.3f, 0.3f, 0.52f);
            indicator.transform.localScale = new Vector3(0.05f, 0.05f, 0.02f);
            
            // Green indicator light
            Renderer indicatorRenderer = indicator.GetComponent<Renderer>();
            Material indicatorMaterial = new Material(Shader.Find("Standard"));
            indicatorMaterial.color = Color.green;
            indicatorMaterial.SetFloat("_Emission", 2f);
            indicatorRenderer.material = indicatorMaterial;
            
            Debug.Log("⚙️ Enhanced workstation with control panel and work surface");
        }
    }
}
