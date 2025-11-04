using UnityEngine;

public class BloodSampleRack : Station
{
    [SerializeField] private Transform[] _rackPositions;
    [SerializeField] private BloodSample _bloodSamplePrefab;
    [SerializeField] private int _initialSampleCount = 5;
    
    private BloodSample[] _samples;
    
    protected override void Awake()
    {
        base.Awake();
        InitializeRackPositions();
        SpawnInitialSamples();
    }
    
    private void InitializeRackPositions()
    {
        if (_rackPositions == null || _rackPositions.Length == 0)
        {
            // Create default positions if none are set
            _rackPositions = new Transform[_initialSampleCount];
            for (int i = 0; i < _initialSampleCount; i++)
            {
                GameObject pos = new GameObject($"Position_{i}");
                pos.transform.parent = transform;
                pos.transform.localPosition = new Vector3(i * 0.2f - (_initialSampleCount * 0.1f), 0.1f, 0);
                _rackPositions[i] = pos.transform;
            }
        }
    }
    
    private void SpawnInitialSamples()
    {
        _samples = new BloodSample[_rackPositions.Length];
        
        for (int i = 0; i < _rackPositions.Length; i++)
        {
            if (_bloodSamplePrefab != null)
            {
                BloodSample sample = Instantiate(_bloodSamplePrefab, _rackPositions[i].position, _rackPositions[i].rotation);
                sample.transform.parent = _rackPositions[i];
                sample.SetState(BloodSample.SampleState.InRack);
                _samples[i] = sample;
            }
        }
    }
    
    public override bool CanAcceptSample(BloodSample sample)
    {
        // Rack can only accept samples that are being returned
        return sample != null && GetAvailablePosition() != null;
    }
    
    public override void PlaceSample(BloodSample sample)
    {
        Transform availablePos = GetAvailablePosition();
        if (availablePos != null && sample != null)
        {
            sample.transform.position = availablePos.position;
            sample.transform.rotation = availablePos.rotation;
            sample.transform.parent = availablePos;
            sample.SetState(BloodSample.SampleState.InRack);
            
            // Update samples array
            for (int i = 0; i < _rackPositions.Length; i++)
            {
                if (_rackPositions[i] == availablePos)
                {
                    _samples[i] = sample;
                    break;
                }
            }
        }
    }
    
    public void RemoveSampleFromRack(BloodSample sample)
    {
        for (int i = 0; i < _samples.Length; i++)
        {
            if (_samples[i] == sample)
            {
                _samples[i] = null;
                sample.transform.parent = null;
                break;
            }
        }
    }
    
    private Transform GetAvailablePosition()
    {
        for (int i = 0; i < _rackPositions.Length; i++)
        {
            if (_samples[i] == null)
            {
                return _rackPositions[i];
            }
        }
        return null;
    }
    
    protected override void OnSamplePlaced(BloodSample sample)
    {
        sample.SetState(BloodSample.SampleState.InRack);
        WorkflowManagerSimple.Instance.OnSampleReturnedToRack(sample);
    }
    
    protected override void OnSampleRemoved(BloodSample sample)
    {
        RemoveSampleFromRack(sample);
        WorkflowManagerSimple.Instance.OnSamplePickedFromRack(sample);
    }
}
