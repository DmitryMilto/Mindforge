using System;
using UnityEngine;

namespace Client.FileManager
{
    [CreateAssetMenu(fileName = "LanguageIcons", menuName = "Client/Language Icons")]
    public class LanguageIcons : ScriptableObject
    {
        [SerializeField] private IconsDictionary _icons;

        public Sprite GetIcon(SystemLanguage language)
        {
            return !_icons.TryGetValue(language, out var result) ? null : result;
        }
        
        [Serializable]
        public class IconsDictionary : SerializableDictionary<SystemLanguage, Sprite> { }
    }
}