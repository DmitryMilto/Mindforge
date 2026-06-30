using System;
using UnityEngine;
using UnityEngine.UI;

public class BotSelectProfileView : APlayerView
{
    [SerializeField] private Button _btn;
    
    private int _presetId;
    private int _faceId;
    public void Initialize(PlayerViewInfo info, StateBotView state,int presetId = -1,int faceId = -1, Action<int,int> onClickBtn = null)
    {
        _morda.sprite = info.MordaSprite;
        _bg.color = info.BodyColor;
        SetState(state);
        gameObject.SetActive(true);
        _presetId = presetId;
        _faceId = faceId;
        _btn.onClick.RemoveAllListeners();
        _btn.onClick.AddListener(() =>
        {
            onClickBtn?.Invoke(_presetId,_faceId);
        });
        
    }

    public void ForceUpdateBorderColor(Color color)
    {
        _stateBorder.color = color;
    }
}
