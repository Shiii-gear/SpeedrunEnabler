# SpeedrunEnabler for Unity

SpeedrunEnabler is a Unity plugin that allows you to easily enable speedrunning features in your game. It provides a simple API for tracking time, splits, and other speedrunning-related data seamlessly.
The tool currently operates via a local TCP connection to communicate directly with speedrun timers, bypassing the need for players to use complex memory-reading scripts (Auto Splitters).

## Installation

1. Open the package manager and select the `Install package from git URL...` option found under the top left dropdown.

    ![From Git URL](Assets~/Images/UPM_ULR.png)

2. Enter the following link `https://github.com/Shiii-gear/SpeedrunEnabler.git`.

    ![Git Input URL](Assets~/Images/UPM_URL_Input.png)

3. Click `Install`.

## Usage

You can use SpeedrunEnabler either through standard C# scripts or via a No-Code approach using UnityEvents.

### 1. The No-Code Approach (Using UnityEvents)
Perfect for Level Designers working with Triggers or UI Buttons.

1. Find the `SpeedrunEnablerCommands` object in your project window (Assets>SpeedrunEnabler>Runtime>SpeedrunEnablerCommands). If you can't find it, you can create a new one with the menu `Tools/Speedrun Enabler/Create Commands Object`.
2. Select any GameObject in your scene with a `UnityEvent` (like a UI `Button`'s OnClick, or a custom Trigger script).
3. Drag and drop the `SpeedrunEnablerCommands` object into the event slot.
4. From the dropdown, select the action you want to trigger:
   - `StartOrResumeSpeedrunTimer()`: Starts the internal IGT.
   - `PauseSpeedrunTimer()`: Pauses the internal IGT (useful during loading screens).
   - `SetSpeedrunTimer(float)`: Overrides the current IGT.
   - `SendCommand(string)`: Sends a specific command to the speedrun tool.

### 2. The Code Approach (C# API)

You can call the static methods from anywhere in your code. Make sure to include the namespace `using SpeedrunEnabler.Runtime;`.

```csharp
using UnityEngine;
using SpeedrunEnabler.Runtime;

public class GameManager : MonoBehaviour
{
    void StartGame()
    {
        // Start the internal timer and send the start command to LiveSplit
        SpeedrunEnabler.SetSpeedrunTimer(0);
        SpeedrunEnabler.StartOrResumeSpeedrunTimer();
        SpeedrunEnabler.SendCommand("start");
    }

    void OnLevelCompleted()
    {
        // Tell LiveSplit to move to the next segment
        SpeedrunEnabler.SendCommand("split");
    }

    async void LoadNextLevelAsync(string sceneName)
    {
        // Pause the timer so loading times aren't counted (IGT pauses)
        SpeedrunEnabler.PauseSpeedrunTimer();

        // Start loading the scene asynchronously
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone) await Task.Yield();

        // Resume the timer once the new scene is ready
        SpeedrunEnabler.StartOrResumeSpeedrunTimer();
    }
}
```

### 3. Displaying the Timer In-Game (Extras)
If you want to simply display the timer to the player, you can use the provided UI script `SpeedrunEnablerTimerUI`.

1. Add a Text or TextMeshProUGUI component to your Canvas.
2. Attach the SpeedrunEnablerTimerUI script to it.
3. Link your text component in the inspector. The text will automatically format and display the current run time.

## Speedrun tools compatibility

- [LiveSplit](https://livesplit.org/): Fully supported via TCP Server. Sending commands on port `16834` (default LiveSplit port) (https://livesplit.org/)
- LogFile: It will create a log file in the root of your project that can be read by tools like WSplit