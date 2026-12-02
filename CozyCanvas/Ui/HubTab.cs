using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace CozyCanvas.Ui
{
    public class HubTab
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string IconName;
        public readonly List<HubPage> Pages = new List<HubPage>();

        internal GameObject Button;
        internal readonly Assembly Source;

        public HubTab(string id, string title, string iconName)
        {
            Source = Assembly.GetCallingAssembly();
            Id = id;
            Title = title;
            IconName = iconName;
        }

        public HubTab AddPage(string title, Action<PanelBuilder> builder)
        {
            Pages.Add(new HubPage(title, builder));
            return this;
        }

        internal string[] Titles => Pages.Select(page => page.Title).ToArray();
    }
}
