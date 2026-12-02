using BepInEx;
using BepInEx.Logging;
using CozyComforts.Modules;
using CozyComforts.Modules.Interface;
using HarmonyLib;
using System.CodeDom;

namespace CozyComforts
{
    public static class PluginInfo
    {
        public const string GUID = "com.nxtdreaming.cozycomfort";
        public const string NAME = "CozyComforts";
        public const string VERSION = "1.0.0";
        public const string ICONPATH = "settingsIcon.png";
    }

    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        internal static Plugin Instance;

        private void Awake()
        {
            Log = Logger;
            Instance = this;

            new Harmony(PluginInfo.GUID).PatchAll();
            Log.LogInfo($"{PluginInfo.NAME} {PluginInfo.VERSION} loaded");

            ModuleLoader.LoadAll(Config);
            MainMenu.Init();
        }

        private void Update() => ModuleLoader.Update();

        private void LateUpdate() => ModuleLoader.LateUpdate();

        private void OnGUI() => ModuleLoader.Gui();
    }
}
