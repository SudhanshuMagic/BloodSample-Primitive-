using UnityEngine;

public class StorageCabinet : Station
{
    [SerializeField] private Transform[] _storageSlots;
    [SerializeField] private int _maxCapacity = 10;
    [SerializeField] private BloodSample[] _storedSamples;
    [SerializeField] private int _currentCount;
    
    protected override void Awake()
    {
        base.Awake();
        InitializeStorageSlots();
        _storedSamples = new BloodSample[_maxCapacity];
    }
    
    private void InitializeStorageSlots()
    {
        if (_storageSlots == null || _storageSlots.Length == 0)
        {
            _storageSlots = new Transform[_maxCapacity];
            
            // Create storage slots in a grid pattern
            int slotsPerRow = Mathf.CeilToInt(Mathf.Sqrt(_maxCapacity));
            
            for (int i = 0; i < _maxCapacity; i++)
            {
                GameObject slot = new GameObject($"StorageSlot_{i}");
                slot.transform.parent = transform;
                
                int row = i / slotsPerRow;
                int col = i % slotsPerRow;
                
                slot.transform.localPosition = new Vector3(
                    col * 0.15f - (slotsPerRow * 0.075f), 
                    0.1f + row * 0.15f, 
                    0
                );
                
                _storageSlots[i] = slot.transform;
            }
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        // Storage cabinet can accept multiple samples, so don't check _isOccupied
        bool isScanned = sample != null && sample.IsScanned;
        bool hasValidState = sample != null && (sample.CurrentState == BloodSample.SampleState.BeingScanned ||
                                               sample.CurrentState == BloodSample.SampleState.BeingMoved ||
                                               sample.CurrentState == BloodSample.SampleState.Scanned);
        
        if (sample != null)
        {
            Debug.Log($"🧪 Storage check for sample {sample.SampleId}: IsScanned={isScanned}, State={sample.CurrentState}, ValidState={hasValidState}");
        }
        
        return sample != null && isScanned && hasValidState;
    }
    
    public override void RemoveSample()
    {
        // Storage cabinets typically don't allow removal, but can be implemented if needed
        if (_currentSample != null)
        {
            for (int i = 0; i < _storedSamples.Length; i++)
            {
                if (_storedSamples[i] == _currentSample)
                {
                    _storedSamples[i] = null;
                    _currentCount--;
                    break;
                }
            }
        }
        
        base.RemoveSample();
    }
    
    private Transform GetAvailableSlot()
    {
        for (int i = 0; i < _storageSlots.Length; i++)
        {
            if (_storedSamples[i] == null)
            {
                return _storageSlots[i];
            }
        }
        return null;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.InStorage);
        
        // Ensure sample stays visible and positioned properly (same as workstation/scanner)
        sample.gameObject.SetActive(true);
        sample.HighlightSample(false); // Remove drag highlighting, show normal red color
        
        // Add a slight upward position to make it more visible (same as workstation/scanner)
        Vector3 pos = sample.transform.position;
        pos.y += 0.1f;
        sample.transform.position = pos;
        
        Debug.Log($"✅ Sample {sample.SampleId} placed ON TOP of storage cabinet - cabinet changes to PINK! Workflow complete!");
        
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleStored(sample);
        
        // Change storage cabinet to pink when sample is placed
        ChangeCabinetToPink();
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleRemovedFromStorage(sample);
    }
    
    private void ChangeCabinetToPink()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            // Change storage cabinet to pink color
            renderer.material.color = Color.magenta; // Bright pink/magenta color
            Debug.Log("🎨 Storage cabinet changed to PINK color!");
        }
    }
    
    private void ResetHighlight()
    {
        HighlightStation(false);
    }
    
    public bool IsFull()
    {
        return _currentCount >= _maxCapacity;
    }
    
    public int GetAvailableSlots()
    {
        return _maxCapacity - _currentCount;
    }
    
    public BloodSample[] GetStoredSamples()
    {
        return _storedSamples;
    }
}
