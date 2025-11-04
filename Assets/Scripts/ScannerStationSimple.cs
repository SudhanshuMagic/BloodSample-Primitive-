using UnityEngine;

public class ScannerStationSimple : Station
{
    [SerializeField] private float _scanningTime = 3f;
    [SerializeField] private bool _isScanning;
    [SerializeField] private KeyCode _scanKey = KeyCode.S;
    [SerializeField] private ParticleSystem _scanEffect;
    [SerializeField] private AudioSource _scanAudio;
    
    private void Update()
    {
        if (_currentSample != null && !_isScanning && Input.GetKeyDown(_scanKey))
        {
            StartScanning();
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        return base.CanAcceptSample(sample) && 
               (sample.CurrentState == BloodSample.SampleState.AtWorkstation || 
                sample.CurrentState == BloodSample.SampleState.BeingMoved) &&
               !sample.IsScanned &&
               !_isScanning;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.BeingScanned);
        
        // Ensure sample stays visible and positioned properly (same as workstation)
        sample.gameObject.SetActive(true);
        sample.HighlightSample(false); // Remove drag highlighting, show normal red color
        
        // Add a slight upward position to make it more visible (same as workstation)
        Vector3 pos = sample.transform.position;
        pos.y += 0.1f;
        sample.transform.position = pos;
        
        Debug.Log($"✅ Sample {sample.SampleId} placed at CYAN scanner and visible! Press {_scanKey} to scan.");
        
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleAtScanner(sample);
        HighlightStation(true);
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        HighlightStation(false);
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleRemovedFromScanner(sample);
    }
    
    private void StartScanning()
    {
        if (_currentSample == null || _isScanning) return;
        
        _isScanning = true;
        
        // Ensure sample stays visible during scanning (same as workstation)
        _currentSample.gameObject.SetActive(true);
        
        Debug.Log($"🔍 Scanning sample {_currentSample.SampleId}... (Sample remains visible on scanner)");
        
        // Start visual and audio effects
        if (_scanEffect != null)
        {
            _scanEffect.Play();
        }
        
        if (_scanAudio != null)
        {
            _scanAudio.Play();
        }
        
        Invoke(nameof(CompleteScanning), _scanningTime);
        
        // Visual feedback
        StartCoroutine(ScanningAnimation());
    }
    
    private void CompleteScanning()
    {
        _isScanning = false;
        
        if (_scanEffect != null)
        {
            _scanEffect.Stop();
        }
        
        if (_currentSample != null)
        {
            // Ensure sample stays visible after scanning (same as workstation)
            _currentSample.gameObject.SetActive(true);
            
            _currentSample.SetScanned(true);
            Debug.Log($"✅ Sample {_currentSample.SampleId} scan complete! Sample is still visible on scanner. Drag it to GREEN storage next!");
            if (WorkflowManagerSimple.Instance != null)
                WorkflowManagerSimple.Instance.OnSampleScanned(_currentSample);
        }
    }
    
    private System.Collections.IEnumerator ScanningAnimation()
    {
        float elapsedTime = 0f;
        Color originalColor = Color.white;
        
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            originalColor = renderer.material.color;
        }
        
        while (elapsedTime < _scanningTime)
        {
            float alpha = Mathf.PingPong(elapsedTime * 3f, 1f);
            if (renderer != null)
            {
                Color scanColor = Color.Lerp(originalColor, Color.cyan, alpha);
                renderer.material.color = scanColor;
            }
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        if (renderer != null)
        {
            renderer.material.color = Color.green; // Show scan complete
            yield return new WaitForSeconds(0.5f);
            renderer.material.color = originalColor;
        }
    }
}
