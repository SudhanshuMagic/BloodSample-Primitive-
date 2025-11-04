using UnityEngine;

public abstract class Station : MonoBehaviour
{
    [SerializeField] protected Transform _samplePlaceholder;
    [SerializeField] protected bool _isOccupied;
    [SerializeField] protected BloodSample _currentSample;
    
    public bool IsOccupied => _isOccupied;
    public BloodSample CurrentSample => _currentSample;
    
    protected virtual void Awake()
    {
        if (_samplePlaceholder == null)
        {
            _samplePlaceholder = transform;
        }
    }
    
    public virtual bool CanAcceptSample(BloodSample sample)
    {
        return !_isOccupied && sample != null;
    }
    
    public virtual void PlaceSample(BloodSample sample)
    {
        if (!CanAcceptSample(sample)) return;
        
        _currentSample = sample;
        _isOccupied = true;
        
        // Position sample on top of the station
        Vector3 stationTop = transform.position + Vector3.up * (transform.localScale.y * 0.5f + 0.2f);
        sample.transform.position = stationTop;
        sample.transform.rotation = Quaternion.identity;
        
        // Re-enable physics so sample sits properly
        Rigidbody rb = sample.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        // Make sure sample stays visible
        sample.gameObject.SetActive(true);
        
        Debug.Log($"✅ Sample {sample.SampleId} placed on {gameObject.name} and visible!");
        
        OnSamplePlaced(sample);
    }
    
    public virtual void RemoveSample()
    {
        if (_currentSample != null)
        {
            _currentSample.transform.parent = null;
            OnSampleRemoved(_currentSample);
            _currentSample = null;
        }
        
        _isOccupied = false;
    }
    
    protected abstract void OnSamplePlaced(BloodSample sample);
    protected abstract void OnSampleRemoved(BloodSample sample);
    
    private Color _originalColor;
    private bool _colorSaved = false;
    
    protected void HighlightStation(bool highlight)
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            // Save original color on first use
            if (!_colorSaved)
            {
                _originalColor = renderer.material.color;
                _colorSaved = true;
            }
            
            // Use original color instead of hardcoded white
            renderer.material.color = highlight ? Color.green : _originalColor;
        }
    }
}
