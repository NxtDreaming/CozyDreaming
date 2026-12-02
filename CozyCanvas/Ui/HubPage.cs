using System;

namespace CozyCanvas.Ui
{
    public class HubPage
    {
        public readonly string Title;
        public readonly Action<PanelBuilder> Builder;

        public HubPage(string title, Action<PanelBuilder> builder)
        {
            Title = title;
            Builder = builder;
        }
    }
}
