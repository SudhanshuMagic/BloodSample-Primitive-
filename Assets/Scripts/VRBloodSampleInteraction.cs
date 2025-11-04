using UnityEngine;

public class VRBloodSampleInteraction : MonoBehaviour
{
    private BloodSample bloodSample;
    private Rigidbody rb;
    private bool isBeingGrabbed = false;
    private Transform grabbingHand = null;
    
    [Header("VR Interaction Settings")]
    public float grabDistance = 0.2f;
    public LayerMask handLayer = -1;
    
    private void Start()
    {
        bloodSample = GetComponent<BloodSample>();
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        // Ensure proper physics settings for VR interaction
        rb.mass = 0.1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 5f;
    }
    
    private void Update()
    {
        if (!isBeingGrabbed)
        {
            CheckForVRHandGrab();
        }
        else
        {
            FollowGrabbingHand();
            CheckForRelease();
        }
    }
    
    private void CheckForVRHandGrab()
    {
        // Check for VR controller input
        if (Input.GetButtonDown("Fire1")) // Primary button on VR controller
        {
            // Check if a VR hand is close enough to grab
            Collider[] nearbyHands = Physics.OverlapSphere(transform.position, grabDistance, handLayer);
            
            foreach (Collider hand in nearbyHands)
            {
                if (hand.CompareTag("VRHand") || hand.name.Contains("Hand") || hand.name.Contains("Controller"))
                {
                    StartGrab(hand.transform);
                    break;
                }
            }
        }
        
        // Also check for mouse input (fallback for testing without VR)
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit) && hit.collider.gameObject == this.gameObject)
            {
                StartGrab(Camera.main.transform); // Use camera as hand for mouse input
            }
        }
    }
    
    private void StartGrab(Transform hand)
    {
        isBeingGrabbed = true;
        grabbingHand = hand;
        
        // Set physics to kinematic while being grabbed
        rb.isKinematic = true;
        
        // Update blood sample state
        if (bloodSample != null)
        {
            bloodSample.SetState(BloodSample.SampleState.BeingMoved);
            bloodSample.HighlightSample(true);
        }
        
        Debug.Log($"🥽 VR Grabbed blood sample: {bloodSample?.SampleId}");
    }
    
    private void FollowGrabbingHand()
    {
        if (grabbingHand != null)
        {
            // Smoothly follow the grabbing hand
            Vector3 targetPosition = grabbingHand.position;
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 10f);
            
            // Optionally match hand rotation
            transform.rotation = Quaternion.Lerp(transform.rotation, grabbingHand.rotation, Time.deltaTime * 5f);
        }
    }
    
    private void CheckForRelease()
    {
        bool shouldRelease = false;
        
        // Check VR controller release
        if (Input.GetButtonUp("Fire1"))
        {
            shouldRelease = true;
        }
        
        // Check mouse release (fallback)
        if (Input.GetMouseButtonUp(0))
        {
            shouldRelease = true;
        }
        
        if (shouldRelease)
        {
            ReleaseGrab();
        }
    }
    
    private void ReleaseGrab()
    {
        isBeingGrabbed = false;
        grabbingHand = null;
        
        // Re-enable physics
        rb.isKinematic = false;
        
        // Check for station placement
        CheckStationPlacement();
        
        // Remove highlight
        if (bloodSample != null)
        {
            bloodSample.HighlightSample(false);
        }
        
        Debug.Log($"🥽 VR Released blood sample: {bloodSample?.SampleId}");
    }
    
    private void CheckStationPlacement()
    {
        // Check if sample is over a station
        Collider[] nearbyStations = Physics.OverlapSphere(transform.position, 1f);
        
        foreach (Collider station in nearbyStations)
        {
            Station stationComponent = station.GetComponent<Station>();
            if (stationComponent != null && stationComponent.CanAcceptSample(bloodSample))
            {
                // Place sample on station
                stationComponent.PlaceSample(bloodSample);
                Debug.Log($"🥽 VR Placed sample on {station.name}");
                return;
            }
        }
        
        // If not placed on station, set to being moved state
        if (bloodSample != null)
        {
            bloodSample.SetState(BloodSample.SampleState.BeingMoved);
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        // Show grab range in scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, grabDistance);
    }
}
