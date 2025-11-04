using UnityEngine;

public class BloodSample : MonoBehaviour
{
    [SerializeField] private string _sampleId;
    [SerializeField] private bool _isScanned;
    [SerializeField] private SampleState _currentState;
    
    private Rigidbody _rigidbody;
    private Collider _collider;
    
    public enum SampleState
    {
        InRack,
        BeingMoved,
        AtWorkstation,
        BeingScanned,
        Scanned,
        InStorage
    }
    
    public string SampleId => _sampleId;
    public bool IsScanned => _isScanned;
    public SampleState CurrentState => _currentState;
    
    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        
        if (string.IsNullOrEmpty(_sampleId))
        {
            _sampleId = System.Guid.NewGuid().ToString().Substring(0, 8);
        }
    }
    
    private void Start()
    {
        _currentState = SampleState.InRack;
        SetPhysicsEnabled(false);
    }
    
    public void SetState(SampleState newState)
    {
        _currentState = newState;
        
        switch (newState)
        {
            case SampleState.BeingMoved:
                SetPhysicsEnabled(true);
                break;
            case SampleState.AtWorkstation:
            case SampleState.InStorage:
                SetPhysicsEnabled(false);
                break;
        }
    }
    
    public void SetScanned(bool scanned)
    {
        _isScanned = scanned;
        if (scanned)
        {
            SetState(SampleState.Scanned);
        }
    }
    
    private void SetPhysicsEnabled(bool enabled)
    {
        if (_rigidbody != null)
        {
            _rigidbody.isKinematic = !enabled;
        }
    }
    
    // Interaction is now handled by InteractionManager through raycasting
    // This provides better control over hold-and-release behavior
    
    public void HighlightSample(bool highlight)
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = highlight ? Color.yellow : Color.red;
        }
    }
}
