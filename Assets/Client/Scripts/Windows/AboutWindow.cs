using System;
using Client;
using DG.Tweening;
using Severex.Legal;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;

public class AboutWindow: BaseWindowAnimatedPosAlpha
{
    [SerializeField] private SettingsButton _removeDataButton;
    [SerializeField] private SettingsButton _privacyButton;
    [SerializeField] private SettingsButton _termsButton;
    [SerializeField] private SettingsButton _consentButton;

    private void Start()
    {
        _removeDataButton.AddListener(OnClickRemoveData);
        _privacyButton.AddListener(OnClickPrivacy);
        _termsButton.AddListener(OnClickTerms);
        _consentButton.AddListener( ()=>SeverexLegal.ShowConsentFromSettings(null));
    }

    public override void OnStartShow()
    {
        UpdatePersonalDataConsentShow();
        
        base.OnStartShow();
    }
    
    private void UpdatePersonalDataConsentShow()
    {
        var needShow = SeverexLegal.IsConsentRegion;
#if UNITY_EDITOR
        needShow = true;
#endif
        
        DDebug.Log($"AdditionalSettingsWindow : UpdatePersonalDataConsentShow : {needShow}");
        _consentButton.gameObject.SetActive(needShow);
    }
    
    private void OnClickRemoveData()
    {
        IsShadowWaitNewWindow = true;
        Close(() => { _windowsManager.OpenWindow<EraseDataWindow>(); });
    }

    private void OnClickPrivacy()
    {
        Application.OpenURL(GameConstants.PrivacyUrl);
    }

    private void OnClickTerms()
    {
        Application.OpenURL(GameConstants.TermsUrl);
    }

    protected override void OnCloseButtonClicked()
    {
        Close(() =>
        {
            _windowsManager.OpenWindow<SettingsWindow>().Initialize();
        });
    }
}