using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Severex.Tools;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public abstract class APlayerView : MonoBehaviour, IAutoInjectable, IDisposable
{
    [Inject] public  BattlesConfig _battlesConfig;

    [SerializeField] protected Image _morda;
    [SerializeField] protected Image _bg;

    [SerializeField] protected Image _stateBg;
    [SerializeField] protected Image _stateBorder;
    [SerializeField] protected Image _stateIcon;

    [SerializeField] protected GameObject _stateGameObject;

    [SerializeField] protected List<RectTransform> _lives;
    [SerializeField] protected List<Image> _livesBgs;
    
    [SerializeField] protected List<RectTransform> _livesPositions;
    [SerializeField] protected RectTransform _livesLayout;
    
    

    [SerializeField] protected TextMeshProUGUI _nameTitle;

    [SerializeField] protected RectTransform _rectTransform;
    [SerializeField] protected CanvasGroup _canvasGroup;
    
    public void SetLivesCount(int lives,bool isPrepareAnimation = false)
    {
        foreach (var gm in _livesPositions)
        {
            gm.gameObject.SetActive(false);
        }

        foreach (var l in _lives)
        {
            l.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < lives; i++)
        {
            _lives[i].gameObject.SetActive(true);
            _lives[i].transform.SetParent(_livesLayout);
            _lives[i].localScale = Vector3.one;
        }

        if (isPrepareAnimation) PrepareLivesAnimation(lives);
    }
    
    public void PrepareLivesAnimation(int lives)
    {
        CoroutineManager.StartCoroutineStatic(SetLivesCoroutine(lives));
    }

    private IEnumerator SetLivesCoroutine(int lives)
    {
        foreach (var gm in _livesPositions)
        {
            gm.gameObject.SetActive(false);
        }
        
        foreach (var gm in _lives)
        {
            gm.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < lives; i++)
        {
            _livesPositions[i].gameObject.SetActive(true);
        }
        
        for (int i = 0; i < lives; i++)
        {
            _lives[i].gameObject.SetActive(true);
            _lives[i].transform.SetParent(_rectTransform);
        }

        yield return null;
        
        for (int i = 0; i < lives; i++)
        {
            _lives[i].transform.position = _livesPositions[i].position;
        }

        yield return null;
        if(lives>0)_livesPositions[lives-1].gameObject.SetActive(false);

    }

    protected void SetLivesColor(Color color)
    {
        foreach (var gm in _livesBgs)
        {
            gm.color = color;
        }
    }
    
    

    public void ForceTurnOff()
    {
        gameObject.SetActive(false);
    }

    public RectTransform GetRectTransform()
    {
        return _rectTransform;
    }

    public CanvasGroup GetCanvasGroup()
    {
        return _canvasGroup;
    }

    public void SetState(StateBotView state)
    {
        var heartColor = new Color32(239, 83, 80, 255);

        switch (state)
        {
            case StateBotView.none:
                _stateGameObject.SetActive(false);
                break;
            case StateBotView.select:
                _stateBorder.sprite = _battlesConfig.GetBorderStateBotView(StateBotView.select);
                _stateIcon.sprite = _battlesConfig.GetIconStateBotView(StateBotView.select);

                var color = _battlesConfig.GetBgColorStateBotView(StateBotView.select);
                _stateBg.color = color ?? Color.red;
                _stateBg.gameObject.SetActive(true);
                _stateIcon.color = Color.white;

                _stateGameObject.SetActive(true);
                break;
            case StateBotView.good_answer:
                _stateBorder.sprite = _battlesConfig.GetBorderStateBotView(StateBotView.good_answer);
                _stateIcon.sprite = _battlesConfig.GetIconStateBotView(StateBotView.good_answer);

                color = _battlesConfig.GetBgColorStateBotView(StateBotView.good_answer);
                _stateBg.color = color ?? Color.red;
                _stateBg.gameObject.SetActive(true);
                _stateIcon.color = Color.white;

                _stateGameObject.SetActive(true);
                break;
            case StateBotView.faster_answer:
                _stateBorder.sprite = _battlesConfig.GetBorderStateBotView(StateBotView.faster_answer);
                _stateIcon.sprite = _battlesConfig.GetIconStateBotView(StateBotView.faster_answer);

                color = _battlesConfig.GetBgColorStateBotView(StateBotView.faster_answer);
                _stateBg.color = color ?? Color.red;
                _stateBg.gameObject.SetActive(true);
                _stateIcon.color = Color.white;

                _stateGameObject.SetActive(true);
                break;
            case StateBotView.bad_answer:
                _stateBorder.sprite = _battlesConfig.GetBorderStateBotView(StateBotView.bad_answer);
                _stateIcon.sprite = _battlesConfig.GetIconStateBotView(StateBotView.bad_answer);

                color = _battlesConfig.GetBgColorStateBotView(StateBotView.bad_answer);
                _stateBg.color = color ?? Color.red;
                _stateBg.gameObject.SetActive(false);
                _stateIcon.color = heartColor;

                _stateGameObject.SetActive(true);
                break;
        }
    }


    public virtual void Dispose()
    {
    }

    public enum StateBotView
    {
        none = 0,
        select = 1,
        good_answer = 2,
        bad_answer = 3,
        faster_answer = 4,
    }


    public class PlayerViewInfo
    {
        public Sprite MordaSprite;
        public Color BodyColor;
        public string Name;
    }


    #region Animation

    [Header("Animation")] [SerializeField] private Image _fakeAnimationIcon;


    public Tween SetStateWithAnimation(StateBotView state,int newLivesCount = -1)
    {
        var seq = DOTween.Sequence();

        if (!gameObject.activeInHierarchy) return seq;
        switch (state)
        {
            case StateBotView.select:
                seq.AppendCallback(() =>
                {
                    _stateGameObject.transform.localScale = Vector3.zero;
                    SetState(state);
                });
                seq.Append(_stateGameObject.transform.DOScale(1, 0.3f)
                    .SetEase(_battlesConfig.ShowStatePlayerViewAnimationCurve));

                break;
            case StateBotView.bad_answer:
                seq.Append(_rectTransform.DOScale(1f, 0.3f));
                seq.Append(_stateGameObject.transform.DOScale(0, 0.3f)
                    .SetEase(_battlesConfig.HideStatePlayerViewAnimationCurve));
                seq.Join(MinusLifeAnimation(newLivesCount));
                seq.AppendCallback(() => { SetState(state); });
                seq.Append(_stateGameObject.transform.DOScale(1, 0.3f)
                    .SetEase(_battlesConfig.ShowStatePlayerViewAnimationCurve));
                // seq.Append(_rectTransform.DOScale(1f, 0.3f));
                
                break;
            case StateBotView.faster_answer:
                _fakeAnimationIcon.sprite = _battlesConfig.GetIconStateBotView(StateBotView.faster_answer);
                _fakeAnimationIcon.gameObject.SetActive(true);
                _fakeAnimationIcon.SetAlpha(0);

                var color1 = _battlesConfig.GetBgColorStateBotView(StateBotView.faster_answer) ?? Color.red;
                seq.Append(_rectTransform.DOScale(1f, 0.3f));
                seq.Append(_stateBg.DOColor(color1, 0.3f));
                seq.Join(_stateIcon.DOFade(0, 0.3f));
                seq.Join(_fakeAnimationIcon.DOFade(1, 0.3f));
                seq.AppendCallback(() =>
                {
                    SetState(state);
                    _stateIcon.SetAlpha(1);
                    _fakeAnimationIcon.gameObject.SetActive(false);
                });
                seq.Append(_stateIcon.transform.DOLocalRotate(new Vector3(0, 0, 13), 0.1f));
                seq.Append(_stateIcon.transform.DOLocalRotate(new Vector3(0, 0, -13), 0.2f));
                seq.Append(_stateIcon.transform.DOLocalRotate(new Vector3(0, 0, 0), 0.1f));
                // seq.Append(_rectTransform.DOScale(1f, 0.3f));

                break;
            case StateBotView.good_answer:
                
                var color = _battlesConfig.GetBgColorStateBotView(StateBotView.good_answer) ?? Color.red;
                seq.Append(_rectTransform.DOScale(1f, 0.3f));
                seq.Append(_stateBg.DOColor(color, 0.3f));
                // seq.Append(_rectTransform.DOScale(1f, 0.3f));

                break;
        }

        return seq;
    }

    private Tween MinusLifeAnimation(int newLivesCount)
    {
        var seq = DOTween.Sequence();
        
        if (newLivesCount == 0)
        {
            seq.Append(_lives[newLivesCount].DOScale(0, 0.3f));
        }
        else
        {
            seq.Append(_lives[newLivesCount].DOScale(0, 0.3f));
            for (int i = 0; i < newLivesCount; i++)
            {
                seq.Join(_lives[i].DOMove(_livesPositions[i].position, 0.3f));
            }
        }
        
        
        return seq;
    }

    #endregion
}