using System;
using DG.Tweening;
using Severex.Windows;
using TMPro;
using UnityEngine;

public class InfoWindow : BaseWindowAnimatedPosAlpha
{
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private TextMeshProUGUI _btnTitle;

    private Action _onClose;

    public void Initialize(string title, string description, string btnTitle, Action closeCallback = null)
    {
        _title.text = title;
        _description.text = description;
        _btnTitle.text = btnTitle;
        _onClose = closeCallback;
    }

    public override Sequence Close()
    {
        return Close(() =>
        {
            _onClose?.Invoke();
            _onClose = null;
        });
    }
}