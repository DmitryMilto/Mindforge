using Client.FileManager;
using Client.Leaderboard;
using Severex.Localizations;
using UnityEditor;

namespace Client.Editor
{
    [CustomPropertyDrawer(typeof(LanguageIcons.IconsDictionary))]
    [CustomPropertyDrawer(typeof(LocalizationImage.LocalizationDictionarySerializableSeverex))]
    [CustomPropertyDrawer(typeof(LeaderboardNames.NicknamesDictionary))]
    public class AnySerializableDictionaryPropertyDrawer : SerializableDictionaryPropertyDrawer { }
}