using Client;
using Severex.Localizations;
using Severex.Tools.Extensions;
using SeverexLifeOpsModule;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


public class QuestionView : AQuestionView
{
    [Inject] public CategoriesManager _categoriesManager;
  
    [SerializeField] private Text _defaultQuestionTextForChineese;
    [SerializeField] private Image _eventIcon;
    
    public void Initialize(QuestionViewInitData data)
    {
        SetQuestionTitle(data.Question);
        SetLevelTitle(_gameManager.GetLevelTitle());
        SetQuestionView(data);

        if (LocalizationManager.CurrentLanguage == "zh")
        {
            _defaultQuestionTextForChineese.gameObject.SetActive(true);
            _questionTitle.gameObject.SetActive(false);
            _defaultQuestionTextForChineese.text = data.Question;
        }
        else
        {
            _defaultQuestionTextForChineese.gameObject.SetActive(false);
            _questionTitle.gameObject.SetActive(true);
            _defaultQuestionTextForChineese.text = string.Empty;
        }
    }
    
    private void SetQuestionView(QuestionViewInitData data)
    {
        _icon.gameObject.SetActive(false);
        var vector = new Vector2(1, data.IsHasImage ? 0 : 1);
        _iconRectTransform.pivot = vector;
        _iconRectTransform.anchorMax = vector;
        _iconRectTransform.anchorMin = vector;
        _iconRectTransform.anchoredPosition = Vector2.zero;

        if (!data.IsEvent)
        {
            _eventIcon.gameObject.SetActive(false);
            _appData.LoadCategoryPreviewBig(data.CategoryKey, SetTexture);
            var info = _categoriesManager.GetCategoryInfo(data.CategoryKey);
            if (info != null)
            {
                _bg.color = info.Color;
                _icon.color = info.Color * 1.15f;
            }
        }
        else
        {
            _eventIcon.gameObject.SetActive(!data.IsHasImage);
            _eventIcon.sprite = LifeOpsManager.DecorationIcon;
            if (data.ColorOfQuestion != null)
            {
                _bg.color = data.ColorOfQuestion.ToColor();
                _icon.color = data.ColorOfQuestion.ToColor() * 1.15f;
            }
           
        }
      
    }
}

public class QuestionViewInitData
{
    public string CategoryKey;
    public string Question;
    public bool IsHasImage;
    public bool IsEvent;
    public string ColorOfQuestion;//only event
}