using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using CozyCanvas.Utilities;

namespace CozyCanvas.Ui
{
    public class PanelBuilder
    {
        private readonly Transform _content;
        private readonly Action _refresh;

        internal PanelBuilder(Transform content, Action refresh)
        {
            _content = content;
            _refresh = refresh;
        }

        public GameObject AddToggle(string text, Action<bool> action, bool state = false)
        {
            var toggleRef = Clone("GameplayUICanvas/OptionsMenu/BG/Buttons/InvertMouse");
            toggleRef.name = $"Toggle_{text}";
            toggleRef.transform.Find("InvertMouseToggle/Label").GetComponent<TMP_Text>().text = text;

            var toggle = toggleRef.GetComponentInChildren<Toggle>(true);
            toggle.onValueChanged = new Toggle.ToggleEvent();
            toggle.SetIsOnWithoutNotify(state);
            toggle.onValueChanged.AddListener(v => action(v));
            return toggleRef;
        }

        public GameObject AddSlider(string text, float min, float max, float value, Action<float> action)
        {
            var sliderRef = Clone("GameplayUICanvas/OptionsMenu/BG/Buttons/MusicVolume");
            sliderRef.name = $"Slider_{text}";
            UnityEngine.Object.DestroyImmediate(sliderRef.transform.Find("MusicMuteToggle").gameObject);

            sliderRef.transform.Find("VolumeLabel").GetComponent<TMP_Text>().text = text;

            var slider = sliderRef.GetComponentInChildren<Slider>(true);
            slider.onValueChanged = new Slider.SliderEvent();
            slider.minValue = min;
            slider.maxValue = max;
            slider.SetValueWithoutNotify(value);
            slider.onValueChanged.AddListener(v => action(v));
            return sliderRef;
        }

        public GameObject AddButton(string text, Action action) => CreateButton(_content, text, action);

        public GameObject AddButtonRow(string text, Action action, string sideText, Action sideAction)
        {
            var row = new GameObject($"Row_{text}", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(_content, false);
            row.GetComponent<LayoutElement>().preferredHeight = 50f;

            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var main = CreateButton(row.transform, text, action).GetComponent<LayoutElement>();
            main.flexibleWidth = 1f;

            var side = CreateButton(row.transform, sideText, sideAction).GetComponent<LayoutElement>();
            side.preferredWidth = 50f;
            side.flexibleWidth = 0f;
            return row;
        }

        public void Refresh() => _refresh();

        private GameObject CreateButton(Transform parent, string text, Action action)
        {
            var button = Clone("GameplayUICanvas/PauseMenu/BG/Buttons/Graphic Options", parent);
            button.name = $"Button_{text}";
            button.transform.Find("Text (TMP)").GetComponent<TMP_Text>().text = text;

            var component = button.GetComponent<Button>();
            component.onClick = new Button.ButtonClickedEvent();
            component.onClick.AddListener(() => action());
            button.AddComponent<LayoutElement>().preferredHeight = 50f;
            return button;
        }

        public GameObject AddDropdown<T>(string text, T selected, Action<T> action) where T : struct, Enum
        {
            T[] values = (T[])Enum.GetValues(typeof(T));
            var names = values.Select(value => Regex.Replace(value.ToString(), "(?<=[a-z])(?=[A-Z])", " ")).ToList();
            return CreateDropdown(text, names, Array.IndexOf(values, selected), index => action(values[index]));
        }

        private GameObject CreateDropdown(string text, List<string> options, int selected, Action<int> action)
        {
            var dropDownRef = Clone("GameplayUICanvas/OptionsMenu/BG/Buttons/Language");
            dropDownRef.name = $"Dropdown_{text}";

            var label = dropDownRef.transform.Find("Label");
            label.GetComponent<TMP_Text>().text = text;
            label.GetComponent<RectTransform>().sizeDelta += new Vector2(100, 0);

            var dropdown = dropDownRef.GetComponentInChildren<TMP_Dropdown>(true);
            dropdown.onValueChanged = new TMP_Dropdown.DropdownEvent();
            dropdown.ClearOptions();
            dropdown.AddOptions(new List<string>(options));
            dropdown.SetValueWithoutNotify(selected);
            dropdown.RefreshShownValue();
            dropdown.onValueChanged.AddListener(i => action(i));

            var dropdownRect = (RectTransform)dropdown.transform;
            dropdownRect.sizeDelta = new Vector2(160f, dropdownRect.sizeDelta.y);
            dropDownRef.AddComponent<LayoutElement>().preferredHeight = 50f;
            return dropDownRef;
        }

        private GameObject Clone(string sourcePath, Transform parent = null)
        {
            GameObject copy = UnityEngine.Object.Instantiate(Utilities.Extension.Template(sourcePath), parent != null ? parent : _content);
            copy.SetActive(true);
            copy.StripLocalization();
            return copy;
        }
    }
}
