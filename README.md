# IVGS Plugin

## Overview

IVGS Plugin is a C# Class Library (.dll) that acts as a bridge between the Unity Simulator and the IVGS Python backend.

The plugin does not perform Text-to-Speech itself. It only forwards commands from the simulator to the backend using Named Pipes.

---

## Architecture

```
Unity Simulator
        │
        ▼
 IVGSPlugin.dll
        │
        ▼
 Named Pipe Communication
        │
        ▼
 IVGS Python Backend
        │
        ├── Read Excel
        ├── AI4Bharat TTS
        └── Play Audio
```

---

## Current Features

- Initialize IVGS Backend
- Send Speak Command
- Send Stop Command
- Auto Launch Backend (Configurable)
- Named Pipe Communication
- JSON Configuration
- Console Test Application

---

## Public API

```csharp
IVGS.Initialize();

IVGS.Speak(10);

IVGS.Stop();

IVGS.Close();
```

---

## Project Structure

```
IVGSPlugin
│
├── Communication
│     └── PipeClient.cs
│
├── Configuration
│     ├── ConfigManager.cs
│     └── PluginConfig.cs
│
├── Config
│     └── Config.json
│
├── Core
│     └── IVGSLauncher.cs
│
├── Models
│     ├── IVGSCommand.cs
│     └── IVGSResponse.cs
│
├── Utils
│     └── Logger.cs
│
├── IVGS.cs
│
└── IVGSPlugin.csproj

IVGSTest
│
└── Program.cs
```

---

## Current Development Status

Completed

- Plugin Architecture
- Named Pipe Client
- Launcher
- Configuration Manager
- JSON Configuration
- Console Test Application
- DLL Build Successful

Pending

- Backend Named Pipe Server Integration
- Backend Communication Testing
- Unity Simulator Integration
- Production Packaging

---

## Configuration

Config.json

```json
{
  "Version": "1.0.0",
  "Runtime": "Python",
  "IVGSExePath": "",
  "PythonExePath": "",
  "BackendScript": "",
  "PipeName": "IVGS_PIPE",
  "AutoLaunch": true,
  "ConnectionTimeout": 5000,
  "LogEnabled": true,
  "LogPath": "Logs\\IVGS.log"
}
```

---

## Development Setup

1. Clone repository

```
git clone <repository-url>
```

2. Open IVGSPlugin.sln in Visual Studio.

3. Restore NuGet Packages.

4. Configure Config.json.

5. Build Solution.

6. Run IVGSTest.

---

## Office PC Setup

1. Clone the repository.

```
git clone <repository-url>
```

2. Open solution in Visual Studio.

3. Restore NuGet packages.

4. Verify Python backend exists.

5. Update Config.json

Example

```
PythonExePath
BackendScript
PipeName
```

6. Build Solution.

7. Connect Plugin with Python Backend.

8. Test using IVGSTest.

---

## Production Changes

Before releasing to the simulator team:

1. Package Python backend as IVGS.exe.

2. Change Config.json

```
Runtime = Executable
```

3. Set

```
IVGSExePath = <Production IVGS.exe Path>
```

4. Disable development paths.

5. Build Release version.

6. Deliver

```
IVGSPlugin.dll
Config.json
IVGS.exe
Required Dependencies
Integration Guide
```

---

## Remaining Tasks

- Implement Named Pipe Server in Python Backend.
- Test Plugin ↔ Backend Communication.
- Verify Speak command.
- Integrate with Unity Simulator.
- Production Packaging.
- Installer Creation.

---

## Version

Current Version

```
1.0.0
```

Status

```
Development
```

---

## Author

Developed by Srinivas Naik

HAL – Intelligent Voice Guidance System (IVGS)
