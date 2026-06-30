using System;
using System.Collections.Generic;
using System.Linq;
using Client;
using Client.Leaderboard;
using Severex.Tools.Extensions;
using UnityEngine;


[CreateAssetMenu(fileName = "BattlesConfig", menuName = "Client/BattlesConfig")]
public class BattlesConfig : ScriptableObject
{
    [SerializeField] private LeaderboardNames _leaderboardNames;
    
    [SerializeField] private List<AvatarPreset> _avatarPresets;

    [SerializeField] private List<KeyValueInfo<APlayerView.StateBotView,Sprite>> _botStateBorderSprites;
    [SerializeField] private List<KeyValueInfo<APlayerView.StateBotView,Sprite>> _botStateIconSprites;
    [SerializeField] private List<KeyValueInfo<APlayerView.StateBotView,Color>> _botStateBgColors;

    [SerializeField] private AnimationCurve _showStatePlayerViewAnimationCurve;
    [SerializeField] private AnimationCurve _hideStatePlayerViewAnimationCurve;


    public AnimationCurve ShowStatePlayerViewAnimationCurve => _showStatePlayerViewAnimationCurve;
    public AnimationCurve HideStatePlayerViewAnimationCurve => _hideStatePlayerViewAnimationCurve;

    public int MaxSymbolsCount;

    public Sprite GetBorderStateBotView(APlayerView.StateBotView key)
    {
        return _botStateBorderSprites.FirstOrDefault(container => container.Key == key)?.Value;
    }
    
    public Sprite GetIconStateBotView(APlayerView.StateBotView key)
    {
        return _botStateIconSprites.FirstOrDefault(container => container.Key == key)?.Value;
    }

    public Color? GetBgColorStateBotView(APlayerView.StateBotView key)
    {
        return _botStateBgColors.FirstOrDefault(container => container.Key == key)?.Value;
    }

    public AvatarPreset GetAvatarPresetById(int id)
    {
        return _avatarPresets.FirstOrDefault(container => container.Id == id);
    }
    

    [Serializable]
    public class AvatarPreset
    {
        [SerializeField] public List<Sprite> Faces;
        [SerializeField] public Color BodyColor;
        [SerializeField] public int Id;
    }
    
    [Serializable]
    public class KeyValueInfo<TKey,TValue> where TKey : Enum
    {
        public TKey Key;
        public TValue Value;
    }
    
    
}


