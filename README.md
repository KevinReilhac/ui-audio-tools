# UI Audio Tools

A collection of ready-to-use Unity components for building audio interfaces and displays.

UI Audio Tools provides audio controls, progress and volume sliders, time displays, animated audio spectrum bars, and subtitle support for Unity UI and TextMesh Pro projects.

## Features

- Audio playback controls: play, pause, toggle, rewind, and stop
- Play/pause icon switching
- Audio progress and volume sliders
- Optional volume icon and PlayerPrefs-based volume persistence
- Current time, remaining time, and progress time displays
- Legacy Text and TextMesh Pro subtitle displayers
- SRT subtitles data import and editor tooling
- Optional localized subtitle data
- Customizable audio spectrum bars powered by `AudioSource.GetSpectrumData`

## Installation

### Unity package

Download the latest `UIAudioTools.unitypackage` file from the [GitHub releases](https://github.com/KevinReilhac/ui-audio-tools/releases), then import it into your Unity project:

1. Open your Unity project.
2. Drag the `.unitypackage` into the Project window.
3. Select **Import**.

### Source

Clone or download this repository, then add the `Assets/ui-audio-tools` folder to your Unity project.

```bash
git clone https://github.com/KevinReilhac/ui-audio-tools.git
```

## Components

### Audio controls

The components under `UI Audio Tools/Controlls` can be added to a scene and connected to an `AudioSource`, a `Button`, or a `Slider`.

- **Audio Controll Button**: controls playback in play, pause, toggle, rewind, or stop mode.
- **Play Pause Icon**: switches between play and pause sprites based on the `AudioSource` state.
- **Audio Progress Slider**: seeks through the current `AudioClip`.
- **Audio Volume Slider**: changes audio volume and optionally keeps the value in `PlayerPrefs`.

### Time display

The time display components support:

- Current playback time
- Remaining playback time
- Current time and total duration

Both the legacy Text and TextMesh Pro implementations can use a custom time format such as `mm\:ss`.

### Subtitles

Create a subtitle asset with **UIAudioTools > New Subtitles**, then import an SRT file with the custom inspector.

Subtitle assets expose text based on the current playback time. The package includes:

- Legacy Text subtitles displayer
- TextMesh Pro subtitles displayer
- Localized subtitles through Unity Localization

Localized subtitles require the Unity Localization package and are enabled automatically when `LOCALIZATION_INSTALLED` is available.

### Audio spectrum

Add **BarsAudioSpectrum** to an object to generate animated spectrum bars.

It supports configuring:

- `AudioSource`
- Bars sprite and color
- Bar count
- Maximum height
- Amplitude power and sensitivity
- Smoothing speed
- Refresh rate

Set the refresh rate to `0` or a negative value to update every frame.

## Requirements

- Unity
- Unity UI
- Optional: TextMesh Pro
- Optional: Unity Localization

## Authors

- [@Kévin "Kebab" Reilhac](https://github.com/KevinReilhac)

## Links

- [GitHub repository](https://github.com/KevinReilhac/ui-audio-tools)
- [Kévin Reilhac website](https://kevinreilhac.github.io)
