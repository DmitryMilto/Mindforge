using Client;
using Client.Managers;
using DG.Tweening;
using Severex.Tools;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class AQuestionView : MonoBehaviour, IAutoInjectable
{
    [Inject] public AppData _appData;
    [Inject] public GameManager _gameManager;
    
    [SerializeField] protected RawImage _questionImage;
    [SerializeField] protected TextMeshProUGUI _questionTitle;
    [SerializeField] protected TextMeshProUGUI _levelTitle;
    [SerializeField] protected Image _bg;
    [SerializeField] protected RawImage _icon;
    [SerializeField] protected RectTransform _iconRectTransform;


    protected void SetQuestionTitle(string text)
    {
        _questionTitle.text = text;
    }

    protected void SetLevelTitle(string text)
    {
        _levelTitle.text = text;
    }
    
    protected void SetTexture(Texture2D texture)
    {
        _icon.texture = texture;
        _icon.gameObject.SetActive(true);
        _icon.DOFade(1, 0.3f);
    }

    public void SetImageActive(Texture2D txt)
    {
        if (txt != null)
        {
            _questionImage.texture = txt;
            _questionImage.gameObject.SetActive(true);
        }
        else
        {
            _questionImage.gameObject.SetActive(false);
        }
    }
    
    public void Dispose()
    {
        if (_questionImage.texture != null)
        {
            _appData.UnloadQuestionPreview(_questionImage.texture.name);
            _questionImage.texture = null;
        }
        
        _questionImage.gameObject.SetActive(false);

        if (_icon != null)
        {
            if (_icon.texture != null)
            {
                _appData.UnloadCategoryPreview(_icon.texture.name);
                _icon.texture = null;
            }

            _icon.DOKill();
            _icon.gameObject.SetActive(false);
            _icon.SetAlpha(0);
            _icon.texture = null;
        }
        
    }
}