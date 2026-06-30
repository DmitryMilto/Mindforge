using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    [SerializeField] private Button _btn;
    [SerializeField] private Image _bg;

    [SerializeField] private Sprite _topSprite;
    [SerializeField] private Sprite _bottomSprite;
    [SerializeField] private Sprite _middleSprite;

    public Button Button => _btn;

    public void AddListener(Action action)
    {
        _btn.onClick.AddListener(()=>
        {
            action?.Invoke();
        });
    }
    
    public void SetState(SettingsButtonState state)
    {
        switch (state)
        {
            case SettingsButtonState.top:
                _bg.sprite = _topSprite;
                break;
            case SettingsButtonState.middle:
                _bg.sprite = _middleSprite;
                break;
            case SettingsButtonState.bottom:
                _bg.sprite = _bottomSprite;
                break;
        }
    }
}

public enum SettingsButtonState
{
    top = 1,
    middle = 2,
    bottom = 3
}