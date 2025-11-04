using UnityEngine;
using System.Collections.Generic;

public class WorkflowManagerSimple : MonoBehaviour
{
    public static WorkflowManagerSimple Instance { get; private set; }
    
    [Header("Workflow Steps")]
    [SerializeField] private WorkflowStep _currentStep;
    [SerializeField] private Queue<BloodSample> _processQueue;
    
    private Dictionary<BloodSample, Vector3> _lastValidPositions;
    
    public enum WorkflowStep
    {
        PickFromRack,
        MoveToWorkstation,
        ProcessAtWorkstation,
        MoveToScanner,
        ScanSample,
        MoveToStorage,
        Complete
    }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _processQueue = new Queue<BloodSample>();
            _lastValidPositions = new Dictionary<BloodSample, Vector3>();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        _currentStep = WorkflowStep.PickFromRack;
        UpdateInstructions();
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.N) && _currentStep == WorkflowStep.Complete)
        {
            AdvanceWorkflow();
        }
    }
    
    private void UpdateInstructions()
    {
        string instruction = GetInstructionForStep(_currentStep);
        Debug.Log($"WORKFLOW: {instruction}");
    }
    
    private string GetInstructionForStep(WorkflowStep step)
    {
        switch (step)
        {
            case WorkflowStep.PickFromRack:
                return "Click on a blood sample from the rack to pick it up.";
            case WorkflowStep.MoveToWorkstation:
                return "Drag the blood sample to the workstation for processing.";
            case WorkflowStep.ProcessAtWorkstation:
                return "Press SPACE at the workstation to process the sample.";
            case WorkflowStep.MoveToScanner:
                return "Move the processed sample to the scanner station.";
            case WorkflowStep.ScanSample:
                return "Press S at the scanner to scan the blood sample.";
            case WorkflowStep.MoveToStorage:
                return "Move the scanned sample to the storage cabinet.";
            case WorkflowStep.Complete:
                return "Sample processing complete! Press N to process another sample.";
            default:
                return "Follow the workflow steps to process blood samples.";
        }
    }
    
    public void OnSamplePickedFromRack(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.PickFromRack)
        {
            _currentStep = WorkflowStep.MoveToWorkstation;
            UpdateInstructions();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleAtWorkstation(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToWorkstation)
        {
            _currentStep = WorkflowStep.ProcessAtWorkstation;
            UpdateInstructions();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleProcessedAtWorkstation(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.ProcessAtWorkstation)
        {
            _currentStep = WorkflowStep.MoveToScanner;
            UpdateInstructions();
        }
    }
    
    public void OnSampleAtScanner(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToScanner)
        {
            _currentStep = WorkflowStep.ScanSample;
            UpdateInstructions();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleScanned(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.ScanSample)
        {
            _currentStep = WorkflowStep.MoveToStorage;
            UpdateInstructions();
        }
    }
    
    public void OnSampleStored(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToStorage)
        {
            _currentStep = WorkflowStep.Complete;
            UpdateInstructions();
        }
        
        if (_lastValidPositions.ContainsKey(sample))
        {
            _lastValidPositions.Remove(sample);
        }
    }
    
    public void OnSampleReturnedToRack(BloodSample sample)
    {
        // Handle sample being returned to rack (reset workflow if needed)
    }
    
    public void OnSampleRemovedFromWorkstation(BloodSample sample)
    {
        // Handle sample removal from workstation
    }
    
    public void OnSampleRemovedFromScanner(BloodSample sample)
    {
        // Handle sample removal from scanner
    }
    
    public void OnSampleRemovedFromStorage(BloodSample sample)
    {
        // Handle sample removal from storage (rare)
    }
    
    public void ReturnSampleToLastValidPosition(BloodSample sample)
    {
        if (_lastValidPositions.ContainsKey(sample))
        {
            sample.transform.position = _lastValidPositions[sample];
        }
    }
    
    private void AdvanceWorkflow()
    {
        _currentStep = WorkflowStep.PickFromRack;
        UpdateInstructions();
    }
    
    public bool IsCorrectStepForAction(WorkflowStep requiredStep)
    {
        return _currentStep == requiredStep;
    }
    
    public WorkflowStep GetCurrentStep()
    {
        return _currentStep;
    }
}
