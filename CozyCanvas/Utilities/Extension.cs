using Networking;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using UnityEngine;

namespace CozyCanvas.Utilities
{
    public static class Extension
    {
        public static BindingFlags protectedFlags = BindingFlags.NonPublic | BindingFlags.Instance;

        private static readonly Dictionary<string, FieldInfo> fieldCache = new Dictionary<string, FieldInfo>();

        public static Transform FindTransformByPath(this string path)
        {
            foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
            {
                if (t.gameObject.scene.name == null) continue;  
                string full = t.name;
                for (Transform p = t.parent; p != null; p = p.parent) 
                    full = p.name + "/" + full;

                if (full == path) return t;
            }
            return null;
        }

        public static T Found<T>() where T : Component => Singleton<T>.InstanceFound() ? Singleton<T>.Instance : null;

        #region Ui
        private static readonly Dictionary<string, GameObject> templates = new Dictionary<string, GameObject>();
        private static Dictionary<string, Sprite> gameSprites;

        public static GameObject Template(string path)
        {
            if (!templates.TryGetValue(path, out GameObject template) || template == null)
            {
                template = path.FindTransformByPath()?.gameObject;
                templates[path] = template;
            }

            return template;
        }

        public static Sprite FindSprite(string source, Assembly resourceAssembly = null)
        {
            if (string.IsNullOrEmpty(source))
            {
                return null;
            }

            if (source.StartsWith("http://") || source.StartsWith("https://"))
            {
                return source.DownloadSprite();
            }

            Sprite embedded = EmbeddedSprite(source, resourceAssembly ?? Assembly.GetCallingAssembly());
            return embedded != null ? embedded : GameSprite(source);
        }

        private static Sprite EmbeddedSprite(string name, Assembly assembly)
        {
            string resource = assembly.GetManifestResourceNames().FirstOrDefault(entry => entry == name || entry.EndsWith($".{name}"));
            if (resource == null)
            {
                return null;
            }

            string key = $"{assembly.FullName}/{resource}";
            if (_cachedSprites.TryGetValue(key, out Sprite cached) && cached != null)
            {
                return cached;
            }

            using (Stream stream = assembly.GetManifestResourceStream(resource))
            using (MemoryStream buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);
                Sprite sprite = buffer.ToArray().SpriteFromBase64();
                _cachedSprites[key] = sprite;
                return sprite;
            }
        }
        private static readonly Dictionary<string, Sprite> _cachedSprites = new Dictionary<string, Sprite>();

        public static Sprite DownloadSprite(this string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return null;
            }

            string cachedPath = Path.Combine(BepInEx.Paths.CachePath, $"{url.Split('/').Last()}.png");
            if (_cachedSprites.TryGetValue(cachedPath, out Sprite cachedSprite) && cachedSprite != null)
            {
                return cachedSprite;
            }

            if (File.Exists(cachedPath))
            {
                try
                {
                    Sprite fromDisk = File.ReadAllBytes(cachedPath).SpriteFromBase64();
                    if (fromDisk != null)
                    {
                        _cachedSprites[cachedPath] = fromDisk;
                        return fromDisk;
                    }

                    File.Delete(cachedPath);
                }
                catch (Exception ex)
                {
                    Logger.LogWarning($"Cached sprite {cachedPath} could not be read:\n{ex}");
                }
            }

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                using (WebClient webClient = new WebClient())
                {
                    webClient.Headers.Add("User-Agent", "UnityPlayer/6000.0.85f2 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)");
                    byte[] imageData = webClient.DownloadData(url);

                    Sprite sprite = imageData.SpriteFromBase64();
                    if (sprite == null)
                    {
                        Logger.LogError($"Sprite.Create failed in DownloadSprite for {url}");
                        return null;
                    }

                    File.WriteAllBytes(cachedPath, imageData);
                    _cachedSprites[cachedPath] = sprite;
                    return sprite;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error in DownloadSprite:\n{ex}");
            }

            return null;
        }
        public static Sprite SpriteFromBase64(this byte[] imageData)
        {
            try
            {
                Texture2D texture = new Texture2D(2, 2);
                if (!texture.LoadImage(imageData))
                {
                    Logger.LogError("ImageConversion failed in DownloadSprite");
                    return null;
                }
                texture.Apply();

                Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new(0.5f, 0.5f), 100, 1, SpriteMeshType.FullRect);
                if (sprite == null)
                {
                    Logger.LogError("Sprite.Create failed in SpriteFromBase64");
                    return null;
                }
                sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
                return sprite;
            }
            catch (Exception ex)
            {
                Logger.LogError($"Error in SpriteFromBase64:\n{ex}");
            }
            return null;
        }


        private static Sprite GameSprite(string name)
        {
            if (gameSprites == null)
            {
                gameSprites = new Dictionary<string, Sprite>();
                foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
                {
                    gameSprites[sprite.name] = sprite;
                }
            }

            return gameSprites.TryGetValue(name, out Sprite result) ? result : null;
        }

        public static void StripLocalization(this GameObject root)
        {
            foreach (LocalizedText text in root.GetComponentsInChildren<LocalizedText>(true))
            {
                UnityEngine.Object.DestroyImmediate(text);
            }
        }

        public static void Clear(this Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.DestroyImmediate(parent.GetChild(i).gameObject);
            }
        }
        #endregion

        #region Reflection
        private static FieldInfo FindField(this object instance, string variableName, BindingFlags bindingFlags)
        {
            Type type = instance.GetType();
            string key = $"{type.FullName}.{variableName}.{(int)bindingFlags}";
            if (!fieldCache.TryGetValue(key, out FieldInfo fieldInfo))
            {
                fieldInfo = type.GetField(variableName, bindingFlags);
                fieldCache[key] = fieldInfo;
            }
            return fieldInfo;
        }
        public static void SetValuePrivate(this object instance, string variableName, object value) => instance.SetValue(variableName, value, protectedFlags);
        public static void SetValue(this object instance, string variableName, object value, BindingFlags bindingFlags)
        {
            instance.FindField(variableName, bindingFlags)?.SetValue(instance, value);
        }

        public static T GetValuePrivate<T>(this object instance, string variableName) => instance.GetValue<T>(variableName, protectedFlags);
        public static T GetValue<T>(this object instance, string variableName, BindingFlags bindingFlags)
        {
            FieldInfo fieldInfo = instance.FindField(variableName, bindingFlags);
            if (fieldInfo == null)
            {
                return default(T);
            }

            object value = fieldInfo.GetValue(instance);
            if (value == null)
            {
                if (default(T) != null)
                {
                    Logger.LogWarning($"Field {variableName} is null but T is a value type");
                }
                return default(T);
            }

            if (typeof(T).IsAssignableFrom(value.GetType()))
            {
                return (T)value;
            }

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (Exception)
            {
                Logger.LogError($"Cannot cast {value.GetType()} to {typeof(T)} for field {variableName}");
                return default(T);
            }
        }
        public static object InvokeMethod(this object instance, string methodName, BindingFlags bindingFlags, params object[] parameters)
        {
            MethodInfo methodInfo = instance.GetType().GetMethod(methodName, bindingFlags);
            if (methodInfo == null)
            {
                Logger.LogError($"Cannot invoke method {methodName}, method is null");
                return default;
            }
            return instance.GetType().GetMethod(methodName, bindingFlags)?.Invoke(instance, parameters);
        }
        #endregion
    }
}
