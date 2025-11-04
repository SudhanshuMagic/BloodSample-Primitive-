using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WorkflowManager : MonoBehaviour
{
    public static WorkflowManager Instance { get; private set; }
    
    [Header("UI Elements")]
    [SerializeField] private Text _instructionText;
    [SerializeField] private Text _statusText;
    [SerializeField] private Button _nextStepButton;
    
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
        UpdateUI();
        
        if (_nextStepButton != null)
        {
            _nextStepButton.onClick.AddListener(AdvanceWorkflow);
        }
    }
    
    private void UpdateUI()
    {
        if (_instructionText != null)
        {
            _instructionText.text = GetInstructionForStep(_currentStep);
        }
        
        if (_statusText != null)
        {
            _statusText.text = $"Current Step: {_currentStep}";
        }
        
        if (_nextStepButton != null)
        {
            _nextStepButton.gameObject.SetActive(_currentStep == WorkflowStep.Complete);
        }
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
                return "Click the Process button at the workstation to prepare the sample.";
            case WorkflowStep.MoveToScanner:
                return "Move the processed sample to the scanner station.";
            case WorkflowStep.ScanSample:
                return "Click the Scan button to scan the blood sample.";
            case WorkflowStep.MoveToStorage:
                return "Move the scanned sample to the storage cabinet.";
            case WorkflowStep.Complete:
                return "Sample processing complete! Click Next to process another sample.";
            default:
                return "Follow the workflow steps to process blood samples.";
        }
    }
    
    public void OnSamplePickedFromRack(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.PickFromRack)
        {
            _currentStep = WorkflowStep.MoveToWorkstation;
            UpdateUI();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleAtWorkstation(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToWorkstation)
        {
            _currentStep = WorkflowStep.ProcessAtWorkstation;
            UpdateUI();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleProcessedAtWorkstation(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.ProcessAtWorkstation)
        {
            _currentStep = WorkflowStep.MoveToScanner;
            UpdateUI();
        }
    }
    
    public void OnSampleAtScanner(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToScanner)
        {
            _currentStep = WorkflowStep.ScanSample;
            UpdateUI();
        }
        
        _lastValidPositions[sample] = sample.transform.position;
    }
    
    public void OnSampleScanned(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.ScanSample)
        {
            _currentStep = WorkflowStep.MoveToStorage;
            UpdateUI();
        }
    }
    
    public void OnSampleStored(BloodSample sample)
    {
        if (_currentStep == WorkflowStep.MoveToStorage)
        {
            _currentStep = WorkflowStep.Complete;
            UpdateUI();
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
        UpdateUI();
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
