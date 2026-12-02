using BepInEx.Configuration;
using CozyCanvas.Utilities;

using CozyComforts.Modules.Interface;
using HarmonyLib;
using UI;
using UnityEngine.InputSystem;

namespace CozyComforts.Modules.LocalPlayer
{
    internal class FirstPerson : IModule, IUpdate
    {
        public static FirstPerson Instance { get; private set; }
        public ConfigEntry<bool> enabled;
        private ConfigEntry<Key> key;
        private bool _wasOn;

        public void Register(ConfigFile config)
        {
            Instance = this;

            enabled = config.Bind("FirstPerson", "Enabled", false, "Walk around in first person");
            key = config.Bind("FirstPerson", "key", Key.F6, "Key that toggles first person mode");

            MainMenu.Add("Player", builder =>
            {
                builder.AddToggle($"FirstPerson [{key.Value}]", value => enabled.Value = value, enabled.Value);
            });
        }

        public void OnUpdate()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[key.Value].wasPressedThisFrame)
            {
                enabled.Value = !enabled.Value;
            }

            var camera = Extension.Found<GameplayCamera>();
            if (camera == null) return;

            if (enabled.Value)
            {
                _wasOn = true;
                var character = GameExtension.LocalCharacter;
                if (character == null || !character.AllowFirstPerson) return;

                camera.SetValuePrivate("mCurrentBasicZoomAmount", 1f);
                if (!camera.IsInFirstPerson)
                {
                    camera.InvokeMethod("SetFirstPersonMode", Extension.protectedFlags, true);
                }
            }
            else if (_wasOn)
            {
                _wasOn = false;
                camera.SetValuePrivate("mCurrentBasicZoomAmount", 0f);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerCharacterAnimation), nameof(PlayerCharacterAnimation.AllowFirstPerson), MethodType.Getter)]
    static class AllowFirstPersonPatch
    {
        static void Postfix(PlayerCharacterAnimation __instance, ref bool __result)
        {
            if (FirstPerson.Instance != null && FirstPerson.Instance.enabled.Value && !__result && !__instance.IsInputBlockedByAnimation && __instance.IsLocal())
            {
                __result = true;
            }
        }
    }

    [HarmonyPatch(typeof(PlayerCharacter), nameof(PlayerCharacter.CanJumpNow), MethodType.Getter)]
    static class FirstPersonJumpPatch
    {
        static void Postfix(PlayerCharacter __instance, ref bool __result)
        {
            if (__result || FirstPerson.Instance == null || !FirstPerson.Instance.enabled.Value)
            {
                return;
            }

            var camera = Extension.Found<GameplayCamera>();
            if (GameExtension.LocalCharacter != __instance || camera == null || !camera.IsInFirstPerson)
            {
                return;
            }

            var interaction = __instance.Interaction;
            var animation = __instance.Animation;

            bool free = !interaction.IsMovementBlocked && interaction.CurrentlyInSeat == null && !interaction.IsEatingFromPot && interaction.CurrentlyControllingObject == null
                && !animation.IsInputBlockedByAnimation && !animation.IsEmoteControllingBody && !animation.IsInDeathAnimation
                && !__instance.Fishing.IsInteractionBlocked && !__instance.CritterCatching.IsInteractionBlocked
                && !__instance.WaterDetection.InDrownState && !__instance.Swimming.IsSwimming
                && !Singleton<ChatPopup>.Instance.IsShown();

            if (free && Singleton<InputManager>.Instance.ControllerMode)
            {
                free = !Singleton<PlayerHubBuildMenu>.Instance.IsShowing;
            }

            __result = free;
        }
    }

    [HarmonyPatch(typeof(GameplayCamera), "LateUpdate")]
    static class FirstPersonLookPatch
    {
        static void Prefix(out bool __state)
        {
            __state = false;
            OptionsManager options = Extension.Found<OptionsManager>();
            if (FirstPerson.Instance == null || !FirstPerson.Instance.enabled.Value || options == null)
            {
                return;
            }

            __state = options.AlwaysControlCamera;
            options.AlwaysControlCamera = true;
        }

        static void Postfix(bool __state)
        {
            OptionsManager options = Extension.Found<OptionsManager>();
            if (options != null && Plugin.Instance != null && FirstPerson.Instance.enabled.Value)
            {
                options.AlwaysControlCamera = __state;
            }
        }
    }
}
