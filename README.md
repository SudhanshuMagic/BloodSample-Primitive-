# Blood Sample Handling Simulation

A 3D Unity simulation for laboratory blood sample handling workflow.

## Overview

This Unity project simulates the complete workflow of handling blood samples in a laboratory environment. The simulation includes:

1. **Blood Sample Rack** - Starting point where samples are stored
2. **Workstation** - Processing station for sample preparation
3. **Scanner Station** - Scanning and analysis of samples
4. **Storage Cabinet** - Final storage location for processed samples

## Workflow Steps

The simulation follows this step-by-step process:

1. **Pick Sample** - Select and pick up a blood sample from the rack
2. **Move to Workstation** - Transport sample to the workstation
3. **Process Sample** - Process the sample at the workstation
4. **Move to Scanner** - Transport processed sample to scanner
5. **Scan Sample** - Scan and analyze the sample
6. **Store Sample** - Move scanned sample to storage cabinet

## Scripts Overview

### Core Components

- **BloodSample.cs** - Manages individual blood sample behavior and states
- **InteractionManager.cs** - Handles mouse interactions and drag-drop functionality
- **WorkflowManager.cs** - Manages the overall simulation workflow and UI feedback

### Station Scripts

- **Station.cs** - Base class for all station types
- **BloodSampleRack.cs** - Manages the initial sample storage rack
- **Workstation.cs** - Handles sample processing functionality
- **ScannerStation.cs** - Manages sample scanning operations
- **StorageCabinet.cs** - Handles final sample storage

## Features

- **Interactive Drag-and-Drop** - Click and drag samples between stations
- **Step-by-Step Guidance** - UI instructions for each workflow step
- **Visual Feedback** - Color-coded highlighting and animations
- **State Management** - Proper tracking of sample states throughout workflow
- **Validation** - Ensures correct workflow sequence

## Setup Instructions

1. Open Unity and create a new 3D project
2. Import all scripts from the `Assets/Scripts/` folder
3. Open the `BloodSampleSimulation` scene
4. Create GameObjects for each station:
   - Blood Sample Rack
   - Workstation
   - Scanner Station
   - Storage Cabinet
5. Attach appropriate scripts to each GameObject
6. Set up UI Canvas with instruction text and buttons
7. Configure sample prefab with BloodSample script

## Usage

1. Start the simulation
2. Follow on-screen instructions
3. Click on blood samples to select them
4. Drag samples to appropriate stations
5. Use station buttons to process/scan samples
6. Complete the workflow by storing samples

## Customization

- Modify `_initialSampleCount` in BloodSampleRack to change number of samples
- Adjust `_processingTime` and `_scanningTime` for different operation durations
- Customize storage capacity by modifying `_maxCapacity` in StorageCabinet
- Add visual effects by attaching ParticleSystem components

## Requirements

- Unity 2020.3 LTS or newer
- 3D rendering pipeline
- Mouse input support

## Future Enhancements

- Add audio feedback for operations
- Implement sample identification labels
- Add performance metrics and timing
- Create multiple sample types
- Add error handling for incorrect procedures
