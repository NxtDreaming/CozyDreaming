<h1 align="center">CozyDreaming</h1>

<p align="center">
  <em>Quality-of-life tools for <b>Cozy Campfire Club</b> (Demo).</em><br>
  <sub>made by <b>NxtDreaming</b></sub>
</p>

<p align="center">
  <img alt="BepInEx" src="https://img.shields.io/badge/BepInEx-5.4-6A462F?style=flat-square">
  <img alt="Unity" src="https://img.shields.io/badge/Unity-6000.0%20(Mono)-F0E3D0?style=flat-square&labelColor=6A462F">
  <a href="LICENSE"><img alt="license" src="https://img.shields.io/badge/license-MIT-E0883A?style=flat-square"></a>
</p>

---

## Projects

| Project | What it is |
|---|---|
| **CozyComforts** | The mod. It loads its features as modules and lists their options in one tab of the game's player hub. |
| **CozyCanvas** | A small library that adds your own tabs and pages to the player hub (the book menu) and builds buttons, toggles, sliders and dropdowns in the game's own style. |

---

## Getting started

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (Mono / x64) into the game folder.
2. Download `CozyCanvas.dll` and `CozyComforts.dll` from the latest release on the [Releases](https://github.com/NxtDreaming/CozyDreaming/releases/latest) page and copy both into `BepInEx/plugins`. Both files are required.
3. Start the game and open the player hub. The CozyComforts tab sits on the left side of the book.

Changes are applied immediately. Settings are stored in `BepInEx/config/com.nxtdreaming.cozycomfort.cfg`.

| Key | What it does |
|-----|--------------|
| **F6** | Toggle first person (can be changed in the config) |

---

## Features

- **Animation effects**: play the blinded, drunk or light-headed walk animation without the gameplay effect
- **First person**: walk around with the camera at your character's eyes
- **No drown**: swim in deep water without drowning
- **Waypoints**: save your position and teleport back with one click, stored in a plain text file

Planned: earmuffs and per-player voice volume.

---

## Building it yourself

1. Install BepInEx into the game folder and start the game once, so the assemblies exist.
2. Adjust `GamePath` in both `.csproj` files if the game lives somewhere else. The projects reference the DLLs straight from the game folder.
3. Run `dotnet build` or build in Visual Studio. The DLLs are copied to `BepInEx/plugins`. Close the game first, it locks the files.

---

## Writing a module

A module is a class that implements `IModule`. It is found and loaded automatically on start.
Add `IUpdate`, `ILateUpdate` or `IGui` to receive the matching callback.

```csharp
internal class MyModule : IModule, IUpdate
{
    private ConfigEntry<bool> _enabled;

    public void Register(ConfigFile config)
    {
        _enabled = config.Bind("My", "Enabled", true, "Enable my feature");
        MainMenu.Add("General", builder => builder.AddToggle("My feature", value => _enabled.Value = value, _enabled.Value));
    }

    public void OnUpdate()
    {
    }
}
```

---

## Using CozyCanvas in your own mod

```csharp
HubTab tab = new HubTab("my.mod", "My Mod", "icon_clipboard")
    .AddPage("General", builder =>
    {
        builder.AddToggle("Enabled", value => Enabled = value, Enabled);
        builder.AddSlider("Speed", 0f, 10f, Speed, value => Speed = value);
        builder.AddButton("Reset", Reset);
    });

UIElements.Register(tab);
```

The icon can be the name of a game sprite, an embedded resource of your mod, or an image URL.

---

## License

[MIT](LICENSE). You may use, change and share the code, but you must keep the copyright notice and give credit to NxtDreaming. The mod is unofficial, and Cozy Campfire Club belongs to its developers. The game's own files are not part of this repository.

---

## Credits

- The settings icon is by [Magnific](https://www.flaticon.com/de/autoren/magnific) from [Flaticon](https://www.flaticon.com).
- [BepInEx](https://github.com/BepInEx/BepInEx) and [HarmonyX](https://github.com/BepInEx/HarmonyX) for the modding groundwork.
- This README was written by Claude.
