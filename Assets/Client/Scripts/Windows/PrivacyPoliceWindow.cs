using System;
using Client;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;
using UnityEngine.UI;


public class PrivacyPoliceWindow : BaseWindowAnimatedPosAlpha
{
    [SerializeField] private TMProLinker _rules;
    [SerializeField] private Button _accept;

    private Action _successAction;


    private void Awake()
    {
        _accept.onClick.AddListener(OnClickAccept);
        _rules.OnLink += OpenLink;
    }

    public void Initialize(Action successAction)
    {
        _successAction = successAction;
    }


    private void OpenLink(string id)
    {
        switch (id)
        {
            case "privacy":
                Application.OpenURL(GameConstants.PrivacyUrl);
                break;
        }
    }

    private void OnClickAccept()
    {
        AppData.PrivacyPoliceAccepted = true;
        Close(() =>
        {
            _successAction?.Invoke();
        });
    }
}
