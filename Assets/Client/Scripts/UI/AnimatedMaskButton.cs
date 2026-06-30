using System;
using Client;
using Client.Data;
using DG.Tweening;
using Severex.Localizations;
using Severex.Tools;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class AnimatedMaskButton : MonoBehaviour, IAutoInjectable
{
    [Inject] private readonly AppData _appData;

    [SerializeField] private Image _shadow;

    [SerializeField] private Image _staticBg;
    [SerializeField] private TextMeshProUGUI _staticTitle;
    [SerializeField] private RawImage _staticIcon;

    [SerializeField] private Image _dynamicBg;
    [SerializeField] private TextMeshProUGUI _dynamicTitle;
    [SerializeField] private RawImage _dynamicIcon;
    [SerializeField] private RectTransform _maskAnimatedRectTransform;
    [SerializeField] private RectTransform _lineRectTransform;
    [SerializeField] private Texture2D _defaultIconTexture;
    [SerializeField] private RectTransform _costView;
    [SerializeField] private RectTransform _staticBlickRectTransform;
    [SerializeField] private RectTransform _dynamicBlickRectTransform;
    [SerializeField] private RectTransform _rectTransformParent;
    [SerializeField] private RectTransform _dynamicObjectRectTransform;
    [SerializeField] private RectTransform _staticObjectRectTransform;

    private float _startSizeMask = 96;
    private float _endSizeMask;
    private const float _posBlick = -30;

    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _defaultColorTitle;
    private const string _defaultTitle = "choose_category_default_title";

    [SerializeField] private Button _button;


    private const int _defaultLineTextSettings = -40;
    private const int _turkishLineTextSettings = -20;


    private Color _bgColorCache;
    private string _titleCache;
    private bool _isPremium;
    private Action<CategoryInfo> _onClick;
    private CategoryInfo _categoryInfo;

    private void Start()
    {
        _button.onClick.AddListener(OnClick);
    }

    public void Initialize(CategoryInfo categoryInfo, Action<CategoryInfo> onClick, bool isPremium = false)
    {
        _categoryInfo = categoryInfo;
        _onClick = onClick;
        _isPremium = isPremium;
        _costView.gameObject.SetActive(isPremium);
        _endSizeMask = 2 * _startSizeMask + _rectTransformParent.rect.width;
        _staticTitle.lineSpacing = LocalizationManager.CurrentLanguage != "tr"
            ? _defaultLineTextSettings
            : _turkishLineTextSettings;
        _dynamicTitle.lineSpacing = LocalizationManager.CurrentLanguage != "tr"
            ? _defaultLineTextSettings
            : _turkishLineTextSettings;
    }

    private void OnClick()
    {
        _onClick?.Invoke(_categoryInfo);
    }

    private void SetTexture(Texture2D texture)
    {
        _dynamicIcon.texture = texture != null ? texture : _defaultIconTexture;
        _dynamicIcon.color = Color.white;
    }

    public void SetDefaultState()
    {
        _costView.localScale = Vector3.zero;
        _maskAnimatedRectTransform.sizeDelta = new Vector2(_startSizeMask, _maskAnimatedRectTransform.sizeDelta.y);
        _lineRectTransform.sizeDelta = new Vector2(_startSizeMask, _lineRectTransform.sizeDelta.y);
        _staticBg.color = _defaultColor;
        _staticTitle.text = _defaultTitle.Translate();
        _staticTitle.color = _defaultColorTitle;
        _staticIcon.color = _defaultColorTitle;
        _shadow.color = _defaultColor;
        _dynamicBlickRectTransform.gameObject.SetActive(false);
        _staticBlickRectTransform.gameObject.SetActive(false);
        _staticIcon.texture = _defaultIconTexture;
    }

    public void PrepareAnimation(Color bgColor, string title, string key)
    {
        _dynamicBg.color = bgColor;
        _dynamicTitle.text = title;
        _appData.LoadCategoryPreview(key, SetTexture);
        _maskAnimatedRectTransform.sizeDelta = new Vector2(_startSizeMask, _maskAnimatedRectTransform.sizeDelta.y);
        _lineRectTransform.sizeDelta = new Vector2(_startSizeMask, _lineRectTransform.sizeDelta.y);
        _dynamicBlickRectTransform.anchoredPosition = new Vector2(_posBlick - _rectTransformParent.rect.width,
            _dynamicBlickRectTransform.anchoredPosition.y);
        _bgColorCache = bgColor;
        _titleCache = title;
        _dynamicBlickRectTransform.gameObject.SetActive(true);
        _dynamicObjectRectTransform.sizeDelta = new Vector2(_staticObjectRectTransform.rect.width,
            _staticObjectRectTransform.rect.height);
    }

    public void SetInteractable(bool state)
    {
        _button.interactable = state;
    }


    public Sequence MaskAnimation(float interval = 0, bool withSound = true)
    {
        var seq = DOTween.Sequence();
        seq.AppendInterval(interval);
        if (withSound)
        {
            seq.AppendCallback(() => AudioManager<AudioKeys.SoundClip>.Play(AudioKeys.SoundClip.FillCategory));
        }

        seq.Append(_maskAnimatedRectTransform.DOSizeDelta(new Vector2(_endSizeMask,
            _maskAnimatedRectTransform.sizeDelta.y), 0.65f).SetEase(Ease.Linear));
        seq.Join(_lineRectTransform.DOSizeDelta(new Vector2(_endSizeMask,
            _lineRectTransform.sizeDelta.y), 0.65f).SetEase(Ease. Linear));
        seq.Join(_shadow.DOColor(_bgColorCache, 0.65f));
        if (_isPremium)
        {
            seq.Append(_dynamicBlickRectTransform.DOAnchorPosX(_posBlick, 0.3f).SetEase(Ease.Linear));
            seq.Join(_costView.DOScale(1, 0.3f));
        }

        seq.AppendCallback(EndAnimation);

        return seq;
    }

    private void EndAnimation()
    {
        _maskAnimatedRectTransform.sizeDelta = new Vector2(_startSizeMask, _maskAnimatedRectTransform.sizeDelta.y);
        _lineRectTransform.sizeDelta = new Vector2(_startSizeMask, _lineRectTransform.sizeDelta.y);
        _staticBg.color = _bgColorCache;
        _staticTitle.text = _titleCache;
        _staticTitle.color = Color.white;
        _staticIcon.color = Color.white;
        _staticBlickRectTransform.gameObject.SetActive(_isPremium);
        _dynamicBlickRectTransform.gameObject.SetActive(false);
        _staticIcon.texture = _dynamicIcon.texture;
    }

    public virtual void Dispose()
    {
        _onClick = null;
        _categoryInfo = null;
    }
}