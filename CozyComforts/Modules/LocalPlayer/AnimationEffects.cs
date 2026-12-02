using BepInEx.Configuration;
using CozyComforts.Modules.Interface;
using HarmonyLib;
using UnityEngine;
using CozyCanvas.Utilities;

namespace CozyComforts.Modules.LocalPlayer
{
    public enum AnimationEffect
    {
        None = 0,
        Blinded = 1,
        Drunk = 2,
        //LightHeaded = 3,
    }

    internal class AnimationEffects : IModule
    {
        public static AnimationEffects Instance { get; private set; }

        private ConfigEntry<AnimationEffect> effect;

        public void Register(ConfigFile config)
        {
            Instance = this;
            effect = config.Bind("AnimationEffects", "Effect", AnimationEffect.None, "Walk animation to play on your character (no gameplay effect)");

            MainMenu.Add("Player", builder =>
            {
                builder.AddDropdown("Walk Effect", effect.Value, value => effect.Value = value);
            });
        }

        public void Apply(Animator animator)
        {
            switch (effect.Value)
            {
                case AnimationEffect.Blinded:
                    Blend(animator, AnimationHashManager.Blind, 1f);
                    ResetWalkTypes(animator);
                    break;
                case AnimationEffect.Drunk:
                    ApplyDrunk(animator);
                    break;
                //case AnimationEffect.LightHeaded:
                //    Blend(animator, AnimationHashManager.LightHeaded, 1f);
                //    break;
            }
        }

        public bool Active => effect.Value != AnimationEffect.None;

        private static void ApplyDrunk(Animator animator)
        {
            bool plainWalk = animator.GetFloat(AnimationHashManager.Sprinting) < 0.01f && animator.GetFloat(AnimationHashManager.Sneaking) < 0.01f;
            bool active = plainWalk && (animator.GetFloat(AnimationHashManager.NormalMovement) > 0.01f || animator.GetFloat(AnimationHashManager.Drunk) > 0.01f);
            if (active)
            {
                animator.SetFloat(AnimationHashManager.NormalMovement, 0f);
            }

            Blend(animator, AnimationHashManager.Drunk, active ? 1f : 0f);
        }

        private static void ResetWalkTypes(Animator animator)
        {
            int[] walkTypes =
            {
                AnimationHashManager.NormalMovement, AnimationHashManager.Sprinting, AnimationHashManager.Sneaking, AnimationHashManager.PointTool,
                AnimationHashManager.PointToolAndSprint, AnimationHashManager.SneakTool, AnimationHashManager.RelaxedTool, AnimationHashManager.RelaxedToolSprint,
                AnimationHashManager.Drunk
            };

            foreach (int hash in walkTypes)
            {
                animator.SetFloat(hash, 0f);
            }
        }

        private static void Blend(Animator animator, int hash, float target)
        {
            animator.SetFloat(hash, Mathf.MoveTowards(animator.GetFloat(hash), target, Time.deltaTime * 6f));
        }
    }

    [HarmonyPatch(typeof(PlayerCharacterAnimation), "Update")]
    internal static class AnimationEffectsPatch
    {
        private static void Postfix(PlayerCharacterAnimation __instance)
        {
            var effects = AnimationEffects.Instance;
            if (effects == null || !effects.Active || !__instance.IsLocal()) return;

            var animator = __instance.GetValuePrivate<Animator>("mAnimator");
            if (animator != null)
            {
                effects.Apply(animator);
            }
        }
    }
}
