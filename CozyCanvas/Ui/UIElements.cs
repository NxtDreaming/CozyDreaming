using UI;
using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CozyCanvas.Utilities;

namespace CozyCanvas.Ui
{
    public static class UIElements
    {
        private const string HarmonyId = "com.nxtdreaming.cozycanvas";
        private static readonly List<HubTab> Tabs = new List<HubTab>();

        private static HubTab activeTab;
        private static bool refreshed;
        private static Transform leftTransform;
        private static GameObject gridPanel;
        private static GameObject panelRoot;
        private static Transform content;
        private static int currentPage;
        private static RectTransform tabColumn;

        private const float TabWidth = 90f;
        private const float TabHeight = 72.76f;

        static UIElements()
        {
            if (!Harmony.HasAnyPatches(HarmonyId))
            {
                new Harmony(HarmonyId).PatchAll(typeof(UIElements).Assembly);
            }
        }

        public static void Register(HubTab tab)
        {
            if (Tabs.Exists(existing => existing.Id == tab.Id)) return;

            Tabs.Add(tab);

            if (leftTransform != null)
                CreateButton(tab);
        }
        public static void Open(HubTab tab, int page = 0)
        {
            var hub = Singleton<PlayerHubUIController>.Instance;
            if (leftTransform == null || tab.Pages.Count == 0 || hub == null) return;

            activeTab = tab;
            gridPanel.SetActive(false);
            panelRoot.SetActive(true);
            hub.InvokeMethod("EnsureRightPageHiddenForCosmetics", Utilities.Extension.protectedFlags);

            var subTabs = leftTransform.Find("SubTabRoot").GetComponent<PlayerHubSubTabRoot>();
            subTabs.SetVisible(true);
            subTabs.Build(tab.Titles, index =>
            {
                subTabs.ApplyVisuals(index);
                ShowPage(index);
            }, page);
            ShowPage(page);
            ApplyTitle();
        }

        internal static void EnsureBuilt(PlayerHubUIController hub)
        {
            var left = hub.transform.Find("TweenParent/LeftPageRoot");
            if (left == null || (leftTransform == left && panelRoot != null)) return;

            leftTransform = left;
            gridPanel = left.Find("PlayerHubGridPanel").gameObject;
            activeTab = null;
            BuildPanel();
            BuildTabColumn();
            Tabs.ForEach(CreateButton);
        }
        internal static void Close()
        {
            if (activeTab == null)
            {
                return;
            }

            activeTab = null;
            panelRoot.SetActive(false);
            gridPanel.SetActive(true);
        }
        internal static void ApplyTitle()
        {
            if (activeTab != null && leftTransform != null)
            {
                leftTransform.Find("PageTitle").GetComponent<TMP_Text>().text = activeTab.Title;
            }
        }

        internal static void RefreshTabs(PlayerHubMainTabRoot root)
        {
            if (refreshed || leftTransform == null) return;

            refreshed = true;
            if (activeTab != null) root.SetSelected(PlayerHubTabType.Count);

            var selectedSprite = root.GetValuePrivate<Sprite>("selectedSprite");
            var unselectedSprite = root.GetValuePrivate<Sprite>("unselectedSprite");
            foreach (HubTab tab in Tabs)
            {
                if (tab.Button == null)
                {
                    continue;
                }

                tab.Button.GetComponent<Image>().sprite = tab == activeTab ? selectedSprite : unselectedSprite;
            }

            refreshed = false;
        }

        private static void BuildPanel()
        {
            panelRoot = new GameObject("CozyPanelRoot", typeof(RectTransform));
            panelRoot.transform.SetParent(leftTransform, false);

            var gridRect = (RectTransform)gridPanel.transform;
            var panelRect = (RectTransform)panelRoot.transform;
            panelRect.anchorMin = gridRect.anchorMin;
            panelRect.anchorMax = gridRect.anchorMax;
            panelRect.offsetMin = gridRect.offsetMin;
            panelRect.offsetMax = gridRect.offsetMax;

            var scroll = Object.Instantiate(gridPanel.transform.Find("ScrollRect").gameObject, panelRect);
            scroll.name = "ScrollRect";
            scroll.transform.Find("Viewport/Content").gameObject.SetActive(false);

            content = scroll.transform.Find("Viewport/SectionsParent");
            content.Clear();
            content.gameObject.SetActive(true);
            content.localPosition = new Vector3(0, 220, 0);

            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(16, 22, 14, 14);
            layout.spacing = 4;
            panelRoot.SetActive(false);
        }
        private static void BuildTabColumn()
        {
            var topPanel = (RectTransform)leftTransform.Find("TopPanelRoot");
            var column = new GameObject("CozyTabRoot", typeof(RectTransform), typeof(VerticalLayoutGroup));
            column.transform.SetParent(topPanel, false);

            var rect = (RectTransform)column.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(-115f, -106.38f);
            rect.sizeDelta = new Vector2(TabHeight, 0f);

            var layout = column.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            column.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            tabColumn = rect;
        }

        private static void CreateButton(HubTab tab)
        {
            var source = leftTransform.Find("TopPanelRoot/MainTabRoot/PlayerHubMainTab (3)").gameObject;

            var slot = new GameObject($"CozySlot_{tab.Id}", typeof(RectTransform), typeof(LayoutElement));
            slot.transform.SetParent(tabColumn, false);
            var slotLayout = slot.GetComponent<LayoutElement>();
            slotLayout.preferredWidth = TabHeight;
            slotLayout.preferredHeight = TabWidth;

            var button = Object.Instantiate(source, slot.transform);
            button.name = $"CozyTab_{tab.Id}";

            Object.DestroyImmediate(button.GetComponent<PlayerHubMainTab>());
            Object.DestroyImmediate(button.GetComponent<ControllerTabNavigation>());
            Object.DestroyImmediate(button.GetComponent<LayoutElement>());

            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(TabWidth, TabHeight);
            rect.localEulerAngles = new Vector3(0f, 0f, 90f);

            var component = button.GetComponent<Button>();
            component.onClick = new Button.ButtonClickedEvent();
            component.onClick.AddListener(() => Open(tab));

            var icon = (RectTransform)button.transform.Find("Icon");
            icon.localScale = new Vector3(0.7f, 0.7f, 0.7f);
            icon.localEulerAngles = new Vector3(0f, 0f, 260f);
            icon.GetComponent<Image>().sprite = Utilities.Extension.FindSprite(tab.IconName, tab.Source);

            tab.Button = button;
        }
        private static void ShowPage(int index)
        {
            content.Clear();
            BuildPage(index);
        }

        private static void RefreshPage()
        {
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                var child = content.GetChild(i).gameObject;
                if (child != null)
                    GameObject.DestroyImmediate(child);
            }

            BuildPage(currentPage);
        }

        private static void BuildPage(int index)
        {
            currentPage = index;
            activeTab.Pages[index].Builder(new PanelBuilder(content, RefreshPage));
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }
    }
}
