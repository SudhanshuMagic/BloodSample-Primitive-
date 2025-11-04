using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Movement Settings")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _mouseSensitivity = 2f;
    [SerializeField] private float _zoomSpeed = 2f;
    
    private Camera _camera;
    private float _rotationX = 0f;
    private float _rotationY = 0f;
    private bool _isInteracting = false;
    
    private void Start()
    {
        _camera = GetComponent<Camera>();
        if (_camera == null)
            _camera = Camera.main;
            
        // Initialize rotation from current camera rotation  
        Vector3 currentRotation = transform.eulerAngles;
        _rotationY = currentRotation.y;
        _rotationX = currentRotation.x;
        
        // Keep cursor visible and free for interaction
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        Debug.Log("🎮 ENHANCED CAMERA CONTROLS:");
        Debug.Log("• Mouse Movement - Look around (works EVEN while dragging!)");
        Debug.Log("• WASD/QE - Move camera (works EVEN while dragging, 20% faster!)");
        Debug.Log("• Left Click + Hold - Pick up and drag blood samples");
        Debug.Log("• Mouse sensitivity reduced 70% while dragging for precision");
        Debug.Log("• Scroll - Zoom in/out OR adjust drag distance");
    }
    
    private void Update()
    {
        HandleMovement();
        HandleSmartMouseLook();
        HandleZoom();
    }
    
    private void HandleMovement()
    {
        Vector3 moveDirection = Vector3.zero;
        
        // WASD movement - works even while dragging blood samples!
        if (Input.GetKey(KeyCode.W)) moveDirection += transform.forward;
        if (Input.GetKey(KeyCode.S)) moveDirection -= transform.forward;
        if (Input.GetKey(KeyCode.A)) moveDirection -= transform.right;
        if (Input.GetKey(KeyCode.D)) moveDirection += transform.right;
        if (Input.GetKey(KeyCode.Q)) moveDirection += Vector3.up;
        if (Input.GetKey(KeyCode.E)) moveDirection -= Vector3.up;
        
        // Slightly faster movement while dragging for easier positioning
        float currentMoveSpeed = _moveSpeed;
        if (_isInteracting)
        {
            currentMoveSpeed *= 1.2f; // 20% faster while dragging
        }
        
        // Apply movement
        transform.position += moveDirection * currentMoveSpeed * Time.deltaTime;
    }
    
    private void HandleSmartMouseLook()
    {
        // Check if we're currently dragging a blood sample
        InteractionManager interactionMgr = FindFirstObjectByType<InteractionManager>();
        _isInteracting = (interactionMgr != null && Input.GetMouseButton(0));
        
        // Mouse look works continuously - even while dragging!
        // This allows camera movement while positioning blood samples
        
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;
        
        // Reduce sensitivity while dragging for more precise control
        if (_isInteracting)
        {
            mouseX *= 0.3f; // Slower camera rotation while dragging
            mouseY *= 0.3f;
        }
        
        // Apply rotation if there's mouse movement
        if (Mathf.Abs(mouseX) > 0.01f || Mathf.Abs(mouseY) > 0.01f)
        {
            // Update rotation values
            _rotationY += mouseX;
            _rotationX -= mouseY;
            
            // Clamp vertical rotation to prevent over-rotation
            _rotationX = Mathf.Clamp(_rotationX, -90f, 90f);
            
            // Apply rotation to camera
            transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0);
        }
    }
    
    private void HandleZoom()
    {
        // Scroll wheel zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (_camera != null)
        {
            _camera.fieldOfView -= scroll * _zoomSpeed * 10f;
            _camera.fieldOfView = Mathf.Clamp(_camera.fieldOfView, 10f, 120f);
        }
    }
}
