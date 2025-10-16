# Unity Development with Vibe Unity

This Unity project includes the **Vibe Unity** package for AI-assisted Unity development.

## Available Unity Tools

### HTTP Server API (Preferred - Unity can stay open)

The Unity Editor runs an HTTP server on port 9876 that accepts JSON commands:

```bash
# Test server connectivity
curl http://172.20.32.1:9876/

# Create scene via HTTP API
curl -X POST http://172.20.32.1:9876/execute \
  -H "Content-Type: application/json" \
  -d '{"action":"create-scene","parameters":{"name":"TestScene","path":"Assets/Scenes"}}'

# Add canvas via HTTP API  
curl -X POST http://172.20.32.1:9876/execute \
  -H "Content-Type: application/json" \
  -d '{"action":"add-canvas","parameters":{"name":"MainCanvas"}}'
```

**Available HTTP Actions:**
- `create-scene` - Create Unity scenes with parameters: `name`, `path`, `type`, `addToBuild`
- `add-canvas` - Add UI canvas with parameters: `name`, `renderMode`, `referenceWidth`, `referenceHeight`

### CLI Commands (Fallback - Unity must be closed)

If HTTP server isn't available, use these batch mode commands:

```bash
# Scene creation
vibe-unity create-scene <SCENE_NAME> <SCENE_PATH> [--type TYPE] [--build]

# Canvas management  
vibe-unity add-canvas <CANVAS_NAME> [--mode MODE] [--width WIDTH] [--height HEIGHT]

# UI elements
vibe-unity add-panel <PANEL_NAME> [--parent PARENT] [--width WIDTH] [--height HEIGHT]
vibe-unity add-button <BUTTON_NAME> [--parent PARENT] [--text TEXT]
vibe-unity add-text <TEXT_NAME> [--parent PARENT] [--text CONTENT] [--size SIZE]

# Utilities
vibe-unity list-types     # Show available scene types
vibe-unity --help         # Show all commands
```

## Scene Types Available
- `Empty` - Completely empty scene
- `DefaultGameObjects` - Scene with Main Camera and Directional Light  
- `2D` - 2D optimized scene setup
- `3D` - 3D optimized scene setup with skybox
- `URP` - Universal Render Pipeline optimized (if URP installed)
- `HDRP` - High Definition Render Pipeline optimized (if HDRP installed)

## Canvas Render Modes
- `ScreenSpaceOverlay` - UI renders on top of everything
- `ScreenSpaceCamera` - UI renders with camera perspective
- `WorldSpace` - UI exists in 3D world space

## Usage Examples

```bash
# Create a complete UI setup
vibe-unity create-scene MainMenu Assets/Scenes/UI --type 2D --build
vibe-unity add-canvas MenuCanvas --mode ScreenSpaceOverlay --width 1920 --height 1080
vibe-unity add-panel MenuPanel --parent MenuCanvas --width 600 --height 400
vibe-unity add-button PlayButton --parent MenuPanel --text "Play Game"
vibe-unity add-button SettingsButton --parent MenuPanel --text "Settings"
vibe-unity add-text TitleText --parent MenuPanel --text "Game Title" --size 32

# Create game levels
vibe-unity create-scene Level1 Assets/Scenes/Levels --type 3D --build
vibe-unity create-scene Level2 Assets/Scenes/Levels --type 3D --build
```

## Important Notes

- **HTTP Method**: Preferred method, Unity Editor can stay open
- **CLI Method**: Requires Unity Editor to be closed first
- **WSL Users**: HTTP server handles WSL→Windows communication automatically
- **Firewall**: May need Windows Firewall rule for port 9876 (see Vibe Unity README)
- **Paths**: Use forward slashes in paths (e.g., `Assets/Scenes/UI`)
- **Output**: Commands provide detailed success/error feedback

## Troubleshooting

**HTTP Server Not Responding:**
1. Check Unity Editor console for server startup messages
2. Verify `Tools → Vibe Unity → HTTP Server Enabled` is checked
3. Test Windows firewall: `netstat -an | findstr :9876`
4. For WSL: May need to disable Windows Public firewall temporarily

**CLI Commands Failing:**
1. Ensure Unity Editor is completely closed
2. Verify project path is correct
3. Check Unity installation is accessible

This tool enables rapid Unity scene and UI creation through simple commands!

⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄VIBE-UNITY⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄⌄

# Vibe Unity Integration Guide (Auto-generated - v2.0.0)

## Claude-Code Automated Workflow

### Primary Development Pattern
```bash
# 1. Validate compilation after code changes
./claude-compile-check.sh
# Exit codes: 0=success, 1=errors, 2=timeout, 3=script error

# 2. Create scenes via JSON (automatic processing)
echo '{"action":"create-scene","name":"TestScene","path":"Assets/Scenes"}' > .vibe-unity/commands/test.json

# 3. Verify results (check logs after 3 seconds)
sleep 3 && cat .vibe-unity/commands/logs/latest.log
```

### Automated Success/Failure Detection
- ✅ **Success Indicators**: Log contains "Scene created successfully" or "STATUS: SUCCESS"
- ❌ **Failure Indicators**: Log contains "ERROR", "FAILED", or compilation errors
- 🔄 **Claude Action**: On failure, immediately report specific error and stop workflow

### File Locations for Claude-Code
- **Compilation Check**: `./claude-compile-check.sh` (auto-installed)
- **JSON Commands**: Drop files in `.vibe-unity/commands/` directory
- **Log Verification**: Check `.vibe-unity/commands/logs/latest.log`
- **Coverage Reports**: `.vibe-unity/commands/coverage-analysis/`
- **Test Template**: `.vibe-unity/commands/test-scene-creation.json`

### Current Component Support (v2.0.0)
- ✅ **UI**: Canvas, Button, Text, Image, ScrollView, TextMeshPro
- ✅ **3D**: Cube, Sphere, Plane, Cylinder, Capsule, Camera, Light
- ⚠️ **Partial**: Rigidbody, Colliders
- ❌ **Missing**: ParticleSystem, custom scripts, animations

### JSON Command Examples for Claude-Code
```json
// Basic scene creation
{"action":"create-scene","name":"MyScene","path":"Assets/Scenes"}

// Multiple commands in batch file
{
  "commands": [
    {"action":"create-scene","name":"MenuScene","path":"Assets/Scenes/UI"},
    {"action":"add-canvas","name":"MainCanvas"},
    {"action":"add-button","name":"PlayButton","parent":"MainCanvas","text":"Play"}
  ]
}

// Add 3D objects
{"action":"add-cube","name":"TestCube","position":[0,1,0],"scale":[2,2,2]}
```

### Claude-Code Decision Tree
1. **After C# changes**: Run `./claude-compile-check.sh`
   - Exit code 0: Proceed with scene creation
   - Exit code 1: Fix compilation errors immediately, report to user
   - Exit code 2+: Report timeout/system issues to user

2. **For scene operations**: Use JSON commands with automatic verification
   - Success: Continue workflow
   - Failure: Report specific error from logs, ask user for guidance

3. **Error Handling**: 
   - **Compilation errors**: STOP and fix errors
   - **Scene creation failures**: STOP, report error, ask user to check Unity Console
   - **Missing components**: Note in summary, continue with supported components

### Development Workflow Status
- **File Watcher**: ✅ ENABLED (automatic JSON processing)
- **Compilation Check**: ✅ AUTOMATED (`./claude-compile-check.sh`)
- **Log Verification**: ✅ AUTOMATED (structured log parsing)
- **Error Detection**: ✅ AUTOMATED (exit codes + log analysis)

## Automated Claude Instructions
* **ALWAYS** run `./claude-compile-check.sh` after modifying C# scripts
* **ONLY proceed** if compilation check returns exit code 0
* **VERIFY scene creation** by checking `.vibe-unity/commands/logs/latest.log` for success/error messages
* **REPORT failures immediately** with specific error details from logs
* **DO NOT** create .meta files unless explicitly requested
* **ASK USER** for guidance only when encountering system-level failures or unsupported features

## For Detailed Usage
- **Full Documentation**: [Package README](./Packages/com.ricoder.vibe-unity/README.md)
- **JSON Schema Examples**: [Package Test Files](./Packages/com.ricoder.vibe-unity/.vibe-unity/commands/)
- **Coverage Analysis**: Check latest report in `.vibe-unity/commands/coverage-analysis/`

^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^VIBE-UNITY^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^

