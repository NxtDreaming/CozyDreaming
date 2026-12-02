using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using CozyComforts.Modules.Interface;

namespace CozyComforts.Modules.Interface
{
    internal static class ModuleLoader
    {
        private static readonly List<IModule> Modules = new List<IModule>();
        private static readonly List<IUpdate> Updates = new List<IUpdate>();
        private static readonly List<ILateUpdate> LateUpdates = new List<ILateUpdate>();
        private static readonly List<IGui> Guis = new List<IGui>();

        public static IReadOnlyList<IModule> Loaded => Modules;

        public static void LoadAll(ConfigFile config)
        {
            IEnumerable<Type> types = typeof(ModuleLoader).Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IModule).IsAssignableFrom(type));

            foreach (Type type in types)
            {
                try
                {
                    var module = (IModule)Activator.CreateInstance(type, true);
                    module.Register(config);
                    AddToLists(module);

                    Plugin.Log.LogInfo($"Module {type.Name} loaded");
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogError($"Module {type.Name} failed to load:\n{ex}");
                }
            }
        }

        public static void Update() => RunCatch(Updates, module => module.OnUpdate());

        public static void LateUpdate() => RunCatch(LateUpdates, module => module.OnLateUpdate());

        public static void Gui() => RunCatch(Guis, module => module.OnGui());

        private static void AddToLists(IModule module)
        {
            Modules.Add(module);

            if (module is IUpdate update)
            {
                Updates.Add(update);
            }

            if (module is ILateUpdate lateUpdate)
            {
                LateUpdates.Add(lateUpdate);
            }

            if (module is IGui gui)
            {
                Guis.Add(gui);
            }
        }

        private static void RunCatch<T>(List<T> list, Action<T> call)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                try
                {
                    call(list[i]);
                }
                catch (Exception ex)
                {
                    Plugin.Log.LogError($"Module {list[i].GetType().Name} threw in {typeof(T).Name} and was disabled for it:\n{ex}");
                    list.RemoveAt(i);
                }
            }
        }
    }
}
