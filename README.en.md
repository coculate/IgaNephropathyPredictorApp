# IgA Nephropathy Progression Prediction Application

A machine learning tool for predicting 3-year progression risk in IgA nephropathy patients, built on Microsoft ML.NET.

## Project Overview

The IgA Nephropathy Progression Prediction Application is a machine learning tool designed to predict the risk of disease progression in IgA nephropathy patients within three years. Built using the Microsoft ML.NET framework, this application can run either as a WPF desktop application or as a Web API service.

## Features

- **Progression Prediction**: Predicts the risk of renal function deterioration within three years based on clinical patient indicators
- **Model Training**: Supports retraining and updating the prediction model using local data
- **Feature Importance Analysis**: Provides Feature Permutation Importance (PFI) evaluation
- **Model Evaluation**: Supports visualization and analysis of R² values
- **Document Export**: Generates prediction reports in Word format

## Input Features

| Feature | Description |
|---------|-------------|
| Age | Age |
| IsMale | Gender (Male = 1, Female = 0) |
| BaselineProteinuria_g_per_day | Baseline urinary protein (g/day) |
| BaselineScr_umolL | Baseline serum creatinine (μmol/L) |
| Hypertension | Hypertension |
| PathologySeverity | Pathological severity |
| TreatmentWithSteroids | Corticosteroid treatment |

## Output Results

- **Progression3yr**: 3-year disease progression risk score
- **Score**: Prediction score

## Technology Stack

- .NET Framework / .NET 6+
- Microsoft ML.NET
- WPF (Desktop Application)
- ASP.NET Core Web API

## System Requirements

- Visual Studio 2019 or later
- .NET SDK 6.0+
- Windows 10/11

## Installation and Execution

### Desktop Application

1. Clone the project to your local machine
2. Open `IgaNephropathyPredictorApp.sln` in Visual Studio
3. Set the startup project to `IgaNephropathyPredictorApp`
4. Press F5 to run, or build the executable

### Web API Service

1. Open the `IGAPredictModel_WebApi` project
2. Run the project; the service defaults to localhost:5000

## Usage Instructions

### Prediction Workflow

1. Click "Train Model" to load data and train the model
2. Enter patient clinical indicators
3. Click "Predict" to obtain the progression risk score

### Model Training

The application supports retraining the model using custom datasets. Ensure the model path is correctly configured to automatically load training data and update model parameters.

## Project Structure

```
├── IgaNephropathyPredictorApp/          # WPF Desktop Application
│   ├── IGAPredictModel.consumption.cs    # Model prediction code
│   ├── IGAPredictModel.training.cs       # Model training code
│   ├── IGAPredictModel.evaluate.cs     # Model evaluation code
│   └── Data/                            # Data directory
└── IGAPredictModel_WebApi/              # Web API Service
```

## Notes

- Ensure the training data CSV file is correctly formatted and includes all required feature columns
- The model file (.mlnet) must be placed in the designated path
- It is recommended to train the model upon first use to ensure prediction accuracy