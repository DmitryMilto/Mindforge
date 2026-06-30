using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Severex.Tools
{
    public static class TexturesManager
    {
        private static Coroutine _loadTextureFromBytesCoroutine;
        
        private static readonly Dictionary<string, LoadingImage> _queueLoadingImages = new(10);
        private static readonly Dictionary<string, ImageTexture> _loadedTextures = new(10);

        public static bool ContainsTexture(string imageId)
        {
            return !string.IsNullOrEmpty(imageId) && _loadedTextures.ContainsKey(imageId);
        }

        public static Texture2D GetTexture(string imageId, bool increment = false)
        {
            if (!ContainsTexture(imageId)) return null;
            
            if (increment)
            {
                _loadedTextures[imageId].Count++;
            }

            return _loadedTextures[imageId].Texture;
        }

        private static Texture2D CreateTexture(byte[] data, TextureFormat textureFormat, Vector2Int size,
            FilterMode filterMode = FilterMode.Bilinear, bool isRawTexture = true)
        {
            Texture2D texture = null;

            if (data != null && data.Length != 0)
            {
                texture = new Texture2D(size.x, size.y, textureFormat, false)
                {
                    filterMode = filterMode
                };

                if (texture != null)
                {
                    try
                    {
                        if (isRawTexture)
                        {
                            texture.LoadRawTextureData(data);
                        }
                        else
                        {
                            texture.LoadImage(data);
                        }
                    }
                    catch (Exception exception)
                    {
                        DDebug.LogException(exception);

                        texture = null;
                    }
                }
            }

            return texture;
        }

        public static void LoadTextureFromBytes(string key, ref byte[] bytes, TextureFormat textureFormat,
            Vector2Int size,
            Action<Texture2D> callback, FilterMode filterMode = FilterMode.Bilinear, bool isRawTexture = true)
        {
            if (_queueLoadingImages.ContainsKey(key))
            {
                _queueLoadingImages[key].Callbacks.Add(callback);
                _queueLoadingImages[key].Count++;
            }
            else
            {
                var item = new LoadingImage()
                {
                    Key = key,
                    Bytes = bytes,
                    TextureFormat = textureFormat,
                    Size = size,
                    FilterMode = filterMode,
                    Count = 1,
                    IsRawTexture = isRawTexture
                };
                item.Callbacks.Add(callback);

                _queueLoadingImages.Add(key, item);
            }

            LoadNextTextureFromBytes();
        }

        public static void StopLoadingTexture(string key, Action<Texture2D> callback = null)
        {
            if (string.IsNullOrEmpty(key) || !_queueLoadingImages.ContainsKey(key)) return;

            _queueLoadingImages[key].Count--;
            if (_queueLoadingImages[key].Count <= 0)
            {
                _queueLoadingImages.Remove(key);
            }
            else
            {
                if (callback != null && _queueLoadingImages[key].Callbacks.Contains(callback))
                {
                    _queueLoadingImages[key].Callbacks.Remove(callback);
                }
            }
        }

        private static void LoadNextTextureFromBytes()
        {
            if (_loadTextureFromBytesCoroutine != null) return;

            var item = GetNextLoadingItem();
            if (item == null) return;

            _loadTextureFromBytesCoroutine =
                CoroutineManager.StartCoroutineStatic(LoadTextureFromBytesCoroutine(item, true));
        }

        private static LoadingImage GetNextLoadingItem()
        {
            if (_queueLoadingImages.Count <= 0) return null;
            
            var key = _queueLoadingImages.Keys.First();
            var item = _queueLoadingImages[key];
            _queueLoadingImages.Remove(key);
            
            return item;
        }

        private static IEnumerator LoadTextureFromBytesCoroutine(LoadingImage loadingImage, bool parent)
        {
            DDebug.Log($"[TexturesManager] LoadTextureFromBytesCoroutine: {loadingImage.Key}");
            if (loadingImage.Bytes != null)
            {
                if (_loadedTextures.ContainsKey(loadingImage.Key))
                {
                    _loadedTextures[loadingImage.Key].Count++;
                }
                else
                {
                    Texture2D texture = null;

                    if (loadingImage.Bytes != null && loadingImage.Bytes.Length > 0)
                    {
                        texture = CreateTexture(loadingImage.Bytes, loadingImage.TextureFormat,
                            loadingImage.Size, loadingImage.FilterMode, loadingImage.IsRawTexture);

                        if (texture == null)
                        {
                            DDebug.LogErrorFormat("[TexturesManager] CreateTexture -> {0}: {1}:{2} ({3})",
                                loadingImage.Key,
                                loadingImage.Size.x,
                                loadingImage.Size.y,
                                loadingImage.Bytes != null
                                    ? loadingImage.Bytes.Length
                                    : -1);
                        }
                    }
                    else
                    {
                        DDebug.LogErrorFormat("[TexturesManager] Bad texture format. {0}: {1}:{2} ({3})",
                            loadingImage.Key,
                            loadingImage.Size.x,
                            loadingImage.Size.y,
                            loadingImage.Bytes != null ? loadingImage.Bytes.Length : 0);
                    }

                    if (texture != null)
                    {
                        texture.name = loadingImage.Key;
                        texture.wrapMode = TextureWrapMode.Clamp;
                        texture.Apply();
                        _loadedTextures.Add(loadingImage.Key, new ImageTexture()
                        {
                            Count = loadingImage.Count,
                            Texture = texture
                        });
                    }
                }

                Texture2D resultTexture = null;
                if (_loadedTextures.ContainsKey(loadingImage.Key))
                {
                    resultTexture = _loadedTextures[loadingImage.Key].Texture;
                }

                loadingImage.SetTexture(resultTexture);
                yield return null;
            }
            else
            {
                loadingImage.SetTexture(null);
            }

            if (parent)
            {
                _loadTextureFromBytesCoroutine = null;
            }

            LoadNextTextureFromBytes();
        }

        public static void UnloadImageTexture(string key, bool force)
        {
            DDebug.Log($"[TexturesManager] UnloadImageTexture: {key} - {force}");

            if (string.IsNullOrEmpty(key) || !_loadedTextures.ContainsKey(key)) return;

            _loadedTextures[key].Count--;
            if (_loadedTextures[key].Count > 0 && !force) return;

            Object.Destroy(_loadedTextures[key].Texture);
            _loadedTextures.Remove(key);
        }

        public static void RemoveImageTexture(string key)
        {
            if (!string.IsNullOrEmpty(key) && _loadedTextures.ContainsKey(key))
            {
                _loadedTextures.Remove(key);
            }
        }

        private class LoadingImage
        {
            public string Key;
            public byte[] Bytes;
            public TextureFormat TextureFormat;
            public FilterMode FilterMode = FilterMode.Bilinear;
            public Vector2Int Size;
            public readonly List<Action<Texture2D>> Callbacks = new List<Action<Texture2D>>();
            public int Count;
            public bool IsRawTexture;

            public void SetTexture(Texture2D texture)
            {
                for (var i = 0; i < Callbacks.Count; i++)
                {
                    Callbacks[i].Invoke(texture);
                }
            }
        }

        private class ImageTexture
        {
            public int Count;
            public Texture2D Texture;
        }
    }
}