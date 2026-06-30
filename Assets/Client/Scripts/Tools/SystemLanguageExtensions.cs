using Severex.Localizations;
using UnityEngine;

namespace Client.Tools
{
    public static class SystemLanguageExtensions
    {
        public static string ToAnalyticString(this SystemLanguageSeverex language)
        {
            switch (language)
            {
                case SystemLanguageSeverex.English: return "en";
                case SystemLanguageSeverex.French: return "fr";
                case SystemLanguageSeverex.Portuguese: return "pt";
                default: return language.ToString();
            }
        }
    }
}