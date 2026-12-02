using System;
using System.Collections.Generic;
using CozyCanvas.Ui;

namespace CozyComforts.Modules
{
    public static class MainMenu
    {
        private static readonly List<string> PageOrder = new List<string>();
        private static readonly Dictionary<string, List<Action<PanelBuilder>>> Sections = new Dictionary<string, List<Action<PanelBuilder>>>();

        public static void Add(string page, Action<PanelBuilder> section)
        {
            if (!Sections.TryGetValue(page, out List<Action<PanelBuilder>> list))
            {
                list = new List<Action<PanelBuilder>>();
                Sections[page] = list;
                PageOrder.Add(page);
            }

            list.Add(section);
        }

        internal static void Init()
        {
            if (PageOrder.Count == 0) return;

            var pluginTab = new HubTab(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.ICONPATH);
            foreach (string page in PageOrder)
            {
                pluginTab.AddPage(page, builder => Sections[page].ForEach(section => section(builder)));
            }

            UIElements.Register(pluginTab);
        }
    }
}
