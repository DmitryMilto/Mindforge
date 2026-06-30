using System;
using System.Collections.Generic;
using Client;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


public class SelectProfileWindow : BaseWindowAnimatedPosAlpha
{
    [Inject] public BattlesConfig _battlesConfig;

    [SerializeField] private EnterNucknameField _enterNicknameField;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private BotSelectProfileView _userView;
    [SerializeField] private TextMeshProUGUI _levelTitle;
    [SerializeField] private Button _saveButton;

    [SerializeField] private List<AvatarsPresets> _views;

    private int _currentPresetId; //in window
    private int _currentFaceId; // in window
    private bool _isLangBtnOnForSettingsWindow;

    private void Start()
    {
        _cancelButton.onClick.AddListener(OnClickCancelButton);
        _saveButton.onClick.AddListener(OnClickSaveButton);
    }

    public void Initialize(bool isLangBtnOnForSettingsBtn)
    {
        var info = AppData.GetPlayerAvatarInfo();

        _currentPresetId = info[0];
        _currentFaceId = info[1];
        _enterNicknameField.Initialize();

        _levelTitle.text = string.Format("select_avatar_window_level_title".Translate(), AppData.PlayerLevel + 1);
        InitializeViews();
        UpdateView();
        _isLangBtnOnForSettingsWindow = isLangBtnOnForSettingsBtn;
    }

    private void InitializeViews()
    {
        var presetId = 0;

        foreach (var preset in _views)
        {
            var faceId = 0;
            var av = _battlesConfig.GetAvatarPresetById(presetId);
            foreach (var view in preset.views)
            {
                view.Initialize(new APlayerView.PlayerViewInfo()
                {
                    BodyColor = av.BodyColor,
                    MordaSprite = av.Faces[faceId],
                    Name = string.Empty
                }, APlayerView.StateBotView.none, presetId, faceId, OnAvatarClicked);
                view.ForceUpdateBorderColor(Color.white);
                faceId++;
            }

            presetId++;
        }
    }

    private void OnAvatarClicked(int presetId, int faceId)
    {
        _currentPresetId = presetId;
        _currentFaceId = faceId;
        UpdateView();
    }

    private void UpdateView()
    {
        _userView.Initialize(new APlayerView.PlayerViewInfo()
        {
            BodyColor = _battlesConfig.GetAvatarPresetById(_currentPresetId).BodyColor,
            MordaSprite = _battlesConfig.GetAvatarPresetById(_currentPresetId)
                .Faces[_currentFaceId],
            Name = AppData.PlayerName
        }, APlayerView.StateBotView.none);

        foreach (var preset in _views)
        {
            foreach (var b in preset.views)
            {
                b.SetState(APlayerView.StateBotView.none);
            }
        }

        _views[_currentPresetId].views[_currentFaceId].SetState(APlayerView.StateBotView.good_answer);
        _views[_currentPresetId].views[_currentFaceId].ForceUpdateBorderColor(Color.white);
    }


    public override void OnHided()
    {
        base.OnHided();
        _enterNicknameField.Dispose();
    }

    private void OnClickCancelButton()
    {
        IsShadowWaitNewWindow = true;
        Close(() => { _windowsManager.OpenWindow<SettingsWindow>().Initialize(isLangButtonOn:_isLangBtnOnForSettingsWindow); });
    }

    private void OnClickSaveButton()
    {
        _enterNicknameField.SaveNickname();
        AppData.SetPlayerAvatarInfo(_currentPresetId, _currentFaceId);
        IsShadowWaitNewWindow = true;
        Close(() => { _windowsManager.OpenWindow<SettingsWindow>().Initialize(isLangButtonOn:_isLangBtnOnForSettingsWindow); });
    }

    [Serializable]
    private class AvatarsPresets //list of lists is non-serializable
    {
        [SerializeField] public List<BotSelectProfileView> views;
    }
}