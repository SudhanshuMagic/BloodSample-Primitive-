using UnityEngine;
using UnityEngine.UI;

public class Workstation : Station
{
    [SerializeField] private Button _processButton;
    [SerializeField] private float _processingTime = 2f;
    [SerializeField] private bool _isProcessing;
    
    private void Start()
    {
        if (_processButton != null)
        {
            _processButton.onClick.AddListener(StartProcessing);
            _processButton.gameObject.SetActive(false);
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        return base.CanAcceptSample(sample) && 
               sample.CurrentState == BloodSample.SampleState.BeingMoved &&
               !_isProcessing;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.AtWorkstation);
        
        if (_processButton != null)
        {
            _processButton.gameObject.SetActive(true);
        }
        
        WorkflowManager.Instance.OnSampleAtWorkstation(sample);
        HighlightStation(true);
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        if (_processButton != null)
        {
            _processButton.gameObject.SetActive(false);
        }
        
        HighlightStation(false);
        WorkflowManager.Instance.OnSampleRemovedFromWorkstation(sample);
    }
    
    private void StartProcessing()
    {
        if (_currentSample == null || _isProcessing) return;
        
        _isProcessing = true;
        _processButton.interactable = false;
        
        Invoke(nameof(CompleteProcessing), _processingTime);
        
        // Visual feedback
        StartCoroutine(ProcessingAnimation());
    }
    
    private void CompleteProcessing()
    {
        _isProcessing = false;
        
        if (_processButton != null)
        {
            _processButton.interactable = true;
        }
        
        if (_currentSample != null)
        {
            WorkflowManager.Instance.OnSampleProcessedAtWorkstation(_currentSample);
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
