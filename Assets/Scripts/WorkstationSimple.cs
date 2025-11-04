using UnityEngine;

public class WorkstationSimple : Station
{
    [SerializeField] private float _processingTime = 2f;
    [SerializeField] private bool _isProcessing;
    [SerializeField] private KeyCode _processKey = KeyCode.Space;
    
    private void Update()
    {
        if (_currentSample != null && !_isProcessing && Input.GetKeyDown(_processKey))
        {
            StartProcessing();
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        return base.CanAcceptSample(sample) && 
               (sample.CurrentState == BloodSample.SampleState.InRack || 
                sample.CurrentState == BloodSample.SampleState.BeingMoved) &&
               !_isProcessing;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.AtWorkstation);
        
        // Ensure sample stays visible and positioned properly
        sample.gameObject.SetActive(true);
        sample.HighlightSample(false); // Remove drag highlighting, show normal red color
        
        // Add a slight upward position to make it more visible
        Vector3 pos = sample.transform.position;
        pos.y += 0.1f;
        sample.transform.position = pos;
        
        Debug.Log($"✅ Sample {sample.SampleId} placed at BLUE workstation and visible! Press {_processKey} to process.");
        
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleAtWorkstation(sample);
        HighlightStation(true);
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        HighlightStation(false);
        if (WorkflowManagerSimple.Instance != null)
            WorkflowManagerSimple.Instance.OnSampleRemovedFromWorkstation(sample);
    }
    
    private void StartProcessing()
    {
        if (_currentSample == null || _isProcessing) return;
        
        _isProcessing = true;
        
        // Ensure sample stays visible during processing
        _currentSample.gameObject.SetActive(true);
        
        Debug.Log($"🔄 Processing sample {_currentSample.SampleId}... (Sample remains visible on workstation)");
        
        Invoke(nameof(CompleteProcessing), _processingTime);
        
        // Visual feedback
        StartCoroutine(ProcessingAnimation());
    }
    
    private void CompleteProcessing()
    {
        _isProcessing = false;
        
        if (_currentSample != null)
        {
            // Ensure sample stays visible after processing
            _currentSample.gameObject.SetActive(true);
            
            Debug.Log($"✅ Sample {_currentSample.SampleId} processing complete! Sample is still visible on workstation. Drag it to CYAN scanner next!");
            if (WorkflowManagerSimple.Instance != null)
                WorkflowManagerSimple.Instance.OnSampleProcessedAtWorkstation(_currentSample);
        }
    }
    
    private System.Collections.IEnumerator ProcessingAnimation()
    {
        float elapsedTime = 0f;
        Color originalColor = Color.white;
        
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            originalColor = renderer.material.color;
        }
        
        while (elapsedTime < _processingTime)
        {
            float alpha = Mathf.PingPong(elapsedTime * 2f, 1f);
            if (renderer != null)
            {
                Color processColor = Color.Lerp(originalColor, Color.blue, alpha);
                renderer.material.color = processColor;
            }
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        if (renderer != null)
        {
            renderer.material.color = originalColor;
        }
    }
}
