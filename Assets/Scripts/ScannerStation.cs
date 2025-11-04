using UnityEngine;
using UnityEngine.UI;

public class ScannerStation : Station
{
    [SerializeField] private Button _scanButton;
    [SerializeField] private float _scanningTime = 3f;
    [SerializeField] private bool _isScanning;
    [SerializeField] private ParticleSystem _scanEffect;
    [SerializeField] private AudioSource _scanAudio;
    
    private void Start()
    {
        if (_scanButton != null)
        {
            _scanButton.onClick.AddListener(StartScanning);
            _scanButton.gameObject.SetActive(false);
        }
        
        if (_scanEffect != null)
        {
            _scanEffect.Stop();
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        return base.CanAcceptSample(sample) && 
               sample.CurrentState == BloodSample.SampleState.BeingMoved &&
               !sample.IsScanned &&
               !_isScanning;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.BeingScanned);
        
        if (_scanButton != null)
        {
            _scanButton.gameObject.SetActive(true);
        }
        
        WorkflowManager.Instance.OnSampleAtScanner(sample);
        HighlightStation(true);
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        if (_scanButton != null)
        {
            _scanButton.gameObject.SetActive(false);
        }
        
        HighlightStation(false);
        WorkflowManager.Instance.OnSampleRemovedFromScanner(sample);
    }
    
    private void StartScanning()
    {
        if (_currentSample == null || _isScanning) return;
        
        _isScanning = true;
        _scanButton.interactable = false;
        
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
        
        if (_scanButton != null)
        {
            _scanButton.interactable = true;
        }
        
        if (_scanEffect != null)
        {
            _scanEffect.Stop();
        }
        
        if (_currentSample != null)
        {
            _currentSample.SetScanned(true);
            WorkflowManager.Instance.OnSampleScanned(_currentSample);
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
