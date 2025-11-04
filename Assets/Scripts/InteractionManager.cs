using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }
    
    [SerializeField] private Camera _playerCamera;
    [SerializeField] private float _dragDistance = 8f; // Distance from camera when dragging
    [SerializeField] private LayerMask _interactionLayer = 1;
    [SerializeField] private float _interactionDistance = 5f;
    
    private BloodSample _selectedSample;
    private bool _isDragging;
    private Vector3 _dragOffset;
    private Transform _dragPlane;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        if (_playerCamera == null)
        {
            _playerCamera = Camera.main;
        }
    }
    
    private void Update()
    {
        HandleMouseInput();
        HandleDragging();
        HandleDistanceAdjustment();
    }
    
    private void HandleMouseInput()
    {
        // Pick up blood sample on left click down
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = _playerCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance, _interactionLayer))
            {
                BloodSample sample = hit.collider.GetComponent<BloodSample>();
                if (sample != null)
                {
                    SelectSample(sample);
                    StartDragging();
                }
            }
        }
        
        // Release blood sample on left click up
        if (Input.GetMouseButtonUp(0) && _isDragging)
        {
            StopDragging();
        }
    }
    
    public void SelectSample(BloodSample sample)
    {
        if (_selectedSample != null)
        {
            _selectedSample.HighlightSample(false);
        }
        
        _selectedSample = sample;
        _selectedSample.HighlightSample(true);
        
        Debug.Log($"🧪 Picked up blood sample {sample.SampleId} - Hold left click to move, release to drop");
    }
    
    private void StartDragging()
    {
        if (_selectedSample == null) return;
        
        _isDragging = true;
        _selectedSample.SetState(BloodSample.SampleState.BeingMoved);
        
        // Use configurable dragging distance from camera (closer to user)
        
        // Calculate initial drag offset with fixed distance
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = _dragDistance;
        Vector3 worldPos = _playerCamera.ScreenToWorldPoint(mousePos);
        _dragOffset = _selectedSample.transform.position - worldPos;
        
        // Disable physics while dragging to prevent disappearing
        Rigidbody rb = _selectedSample.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        
        Debug.Log($"🧪 Dragging sample at comfortable distance: {_dragDistance} units from camera");
        Debug.Log("🎮 Enhanced controls active: Mouse look + WASD movement work while dragging!");
    }
    
    private void HandleDragging()
    {
        if (!_isDragging || _selectedSample == null) return;
        
        // Use configurable distance for consistent positioning
        
        // Get mouse position and convert to world space
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = _dragDistance;
        Vector3 worldPos = _playerCamera.ScreenToWorldPoint(mousePos);
        
        // Calculate target position with offset
        Vector3 targetPosition = worldPos + _dragOffset;
        
        // Ensure the sample stays within reasonable bounds
        targetPosition.y = Mathf.Max(targetPosition.y, 0.5f); // Don't go below ground
        
        // Update sample position directly for responsive control
        _selectedSample.transform.position = targetPosition;
    }
    
    private void StopDragging()
    {
        if (_selectedSample == null) return;
        
        _isDragging = false;
        
        // Re-enable physics
        Rigidbody rb = _selectedSample.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero; // Stop any momentum
        }
        
        Debug.Log($"🧪 Released blood sample {_selectedSample.SampleId}");
        Debug.Log("🎮 Mouse look and WASD movement continue to work normally!");
        
        // Check for drop zones with larger radius
        Collider[] colliders = Physics.OverlapSphere(_selectedSample.transform.position, 1.5f);
        foreach (Collider col in colliders)
        {
            Station station = col.GetComponent<Station>();
            if (station != null && station.CanAcceptSample(_selectedSample))
            {
                station.PlaceSample(_selectedSample);
                _selectedSample.HighlightSample(false);
                Debug.Log($"✅ Sample placed at {station.name}");
                _selectedSample = null;
                return;
            }
        }
        
        // If no valid drop zone, return to original position or workstation
        Debug.Log("⚠️ Invalid drop location - returning sample to last valid position");
        if (WorkflowManagerSimple.Instance != null)
        {
            WorkflowManagerSimple.Instance.ReturnSampleToLastValidPosition(_selectedSample);
        }
        _selectedSample.HighlightSample(false);
        _selectedSample = null;
    }
    
    private void HandleDistanceAdjustment()
    {
        // Allow adjusting drag distance with scroll wheel while dragging
        if (_isDragging && _selectedSample != null)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.01f)
            {
                _dragDistance += scroll * 5f; // Adjust by 5 units per scroll
                _dragDistance = Mathf.Clamp(_dragDistance, 3f, 20f); // Keep within reasonable bounds
                
                Debug.Log($"🎯 Drag distance adjusted to: {_dragDistance:F1} units");
            }
        }
    }
}
