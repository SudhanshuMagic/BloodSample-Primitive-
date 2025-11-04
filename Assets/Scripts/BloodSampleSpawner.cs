using UnityEngine;

public class BloodSampleSpawner : MonoBehaviour
{
    [Header("Blood Sample Spawning")]
    [SerializeField] private int _sampleCount = 5;
    [SerializeField] private Material _bloodMaterial;
    
    private GameObject[] _bloodSamples;
    
    private void Start()
    {
        // Slight delay to ensure rack is created first
        Invoke(nameof(SpawnBloodSamples), 0.5f);
    }
    
    private void SpawnBloodSamples()
    {
        Debug.Log("🧪 Spawning blood sample tubes...");
        
        // Find the blood sample rack
        GameObject rack = GameObject.Find("BloodSampleRack");
        if (rack == null)
        {
            Debug.LogError("Blood Sample Rack not found!");
            return;
        }
        
        // Create blood material if not assigned
        if (_bloodMaterial == null)
        {
            _bloodMaterial = new Material(Shader.Find("Standard"));
            _bloodMaterial.color = Color.red;
            _bloodMaterial.SetFloat("_Metallic", 0.3f);
            _bloodMaterial.SetFloat("_Glossiness", 0.7f);
        }
        
        _bloodSamples = new GameObject[_sampleCount];
        
        // Spawn samples on the rack
        for (int i = 0; i < _sampleCount; i++)
        {
            Vector3 spawnPosition = rack.transform.position + new Vector3(
                (i - 2) * 0.4f, // Spread along X axis
                0.3f,           // Positioned IN the rack, not above it
                0f
            );
            
            _bloodSamples[i] = CreateBloodSampleTube(spawnPosition, i);
        }
        
        Debug.Log($"✅ Created {_sampleCount} blood sample tubes on the rack!");
        Debug.Log("🖱️ Click and drag the RED tubes to move them between stations");
    }
    
    private GameObject CreateBloodSampleTube(Vector3 position, int index)
    {
        // Create cylinder for test tube shape
        GameObject sample = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        sample.name = $"BloodSample_{index + 1}";
        
        // Position and scale to look like a realistic test tube (slightly taller and thinner)
        sample.transform.position = position;
        sample.transform.localScale = new Vector3(0.12f, 0.35f, 0.12f);
        
        // Apply red material
        Renderer renderer = sample.GetComponent<Renderer>();
        renderer.material = _bloodMaterial;
        
        // Add physics
        Rigidbody rb = sample.AddComponent<Rigidbody>();
        rb.mass = 0.1f;
        rb.linearDamping = 3f;
        rb.angularDamping = 10f;
        
        // Add BloodSample script for interaction
        BloodSample bloodScript = sample.AddComponent<BloodSample>();
        
        // Set to interactable layer
        sample.layer = 8; // Interactable layer
        
        // Add glow effect
        Light glowLight = sample.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.color = Color.red;
        glowLight.intensity = 0.3f;
        glowLight.range = 1f;
        
        return sample;
    }
    
    public void RespawnSample(int index)
    {
        if (index >= 0 && index < _bloodSamples.Length && _bloodSamples[index] == null)
        {
            GameObject rack = GameObject.Find("BloodSampleRack");
            if (rack != null)
            {
                Vector3 spawnPosition = rack.transform.position + new Vector3(
                    (index - 2) * 0.4f,
                    0.8f,
                    0f
                );
                
                _bloodSamples[index] = CreateBloodSampleTube(spawnPosition, index);
            }
        }
    }
    
    [ContextMenu("Spawn Blood Samples Now")]
    public void ForceSpawnSamples()
    {
        SpawnBloodSamples();
    }
}
