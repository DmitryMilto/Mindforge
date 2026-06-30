using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuButtonView : MonoBehaviour
{
    [SerializeField] protected Button _btn;
    [SerializeField] protected Image _bg;
    [SerializeField] protected Color _enabledColor;
    [SerializeField] protected Color _disabledColor;
    [SerializeField] protected Color _enabledColorTitle;
    [SerializeField] protected Color _disabledColorTitle;
    [SerializeField] protected TextMeshProUGUI _bottomTitle;
    [SerializeField] protected TextMeshProUGUI _upperTitle;
    
    protected Action _onClick;
    
    private void Start()
    {
        _btn.onClick.AddListener(() =>
        {
            _onClick?.Invoke();
        });
    }

    public void Initialize(bool state,string upperText,string bottomText,Action onClick)
    {
        _onClick = onClick;
        _bg.color = state ? _enabledColor : _disabledColor;
        _bottomTitle.color = state ? _enabledColorTitle : _disabledColorTitle;
        _upperTitle.color = state ? _enabledColorTitle : _disabledColorTitle;
        _btn.interactable = state;
        _upperTitle.text = upperText;
        _bottomTitle.text = bottomText;
        _upperTitle.gameObject.SetActive(upperText != string.Empty);
        _bottomTitle.gameObject.SetActive(bottomText != string.Empty);
    }
}
