# CozyDreaming

Quality-of-life tools for **Cozy Campfire Club** (Demo), built on [BepInEx 5](https://github.com/BepInEx/BepInEx).

| Project | What it is |
|---|---|
| **CozyCanvas** | A small library that adds your own tabs and pages to the game's player hub (the book menu) and builds buttons, toggles, sliders and dropdowns in the game's own style. |
| **CozyComforts** | The mod itself. It loads its features as modules and lists their options in one hub tab. |

## Install

1. Install BepInEx 5 into the game folder.
2. Copy `CozyCanvas.dll` and `CozyComforts.dll` into `BepInEx/plugins`.
3. Start the game and open the player hub. The CozyComforts tab is on the left side of the book.

## Build

1. Set `GamePath` in both `.csproj` files if your game is not in the default Steam folder.
2. Build with `dotnet build` or Visual Studio. The DLLs are copied to `BepInEx/plugins` when the game is closed.

## Modules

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

## License

[MIT](LICENSE). You may use, change and share the code, but you must keep the copyright notice and give credit to NxtDreaming.

## Credits

- The settings icon is by [Magnific](https://www.flaticon.com/de/autoren/magnific) from [Flaticon](https://www.flaticon.com).
- [BepInEx](https://github.com/BepInEx/BepInEx) and [HarmonyX](https://github.com/BepInEx/HarmonyX) make the modding possible.
