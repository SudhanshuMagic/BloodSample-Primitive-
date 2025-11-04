using UnityEngine;

public class SampleVisibilityChecker : MonoBehaviour
{
    private void Start()
    {
        // Check sample visibility every 2 seconds
        InvokeRepeating(nameof(CheckSampleVisibility), 2f, 2f);
    }
    
    private void CheckSampleVisibility()
    {
        // Find all blood samples in the scene
        BloodSample[] samples = FindObjectsByType<BloodSample>(FindObjectsSortMode.None);
        
        int visibleCount = 0;
        int totalCount = samples.Length;
        
        foreach (BloodSample sample in samples)
        {
            if (sample != null && sample.gameObject.activeInHierarchy)
            {
                visibleCount++;
                
                // Check sample visibility at all stations
                string stationName = GetStationName(sample.CurrentState);
                if (!string.IsNullOrEmpty(stationName))
                {
                    if (!sample.gameObject.activeInHierarchy)
                    {
                        Debug.LogWarning($"⚠️ Sample {sample.SampleId} at {stationName} was hidden - making visible!");
                        sample.gameObject.SetActive(true);
                    }
                    else
                    {
                        Debug.Log($"✅ Sample {sample.SampleId} at {stationName} is visible at {sample.transform.position}");
                    }
                }
            }
        }
        
        if (totalCount > 0)
        {
            Debug.Log($"🧪 Sample visibility check: {visibleCount}/{totalCount} samples are visible");
        }
    }
    
    private string GetStationName(BloodSample.SampleState state)
    {
        switch (state)
        {
            case BloodSample.SampleState.InRack:
                return "GRAY Rack";
            case BloodSample.SampleState.AtWorkstation:
                return "BLUE Workstation";
            case BloodSample.SampleState.BeingScanned:
                return "CYAN Scanner";
            case BloodSample.SampleState.InStorage:
                return "GREEN Storage";
            case BloodSample.SampleState.Scanned:
                return "Scanner (Scanned)";
            default:
                return "";
        }
    }
    
    private void OnDestroy()
    {
        CancelInvoke();
    }
}
