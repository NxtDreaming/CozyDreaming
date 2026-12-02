using BepInEx.Configuration;
using CozyCanvas.Utilities;
using CozyComforts.Modules.Interface;
using System.Drawing.Printing;

namespace CozyComforts.Modules.LocalPlayer
{
    internal class NoDrown : IModule
    {

        private WorldGameSettings gameSettings;

        public void Register(ConfigFile config)
        {
            MainMenu.Add("Player", builder =>
            {
                builder.AddToggle("No drown", b =>
                {
                    if (gameSettings == null) gameSettings = Extension.Found<WorldGameSettings>();

                    if (b) gameSettings.WaterDrownDepth = 200;
                    else gameSettings.WaterDrownDepth = 0.8f;
                });
            });
        }
    }
}
