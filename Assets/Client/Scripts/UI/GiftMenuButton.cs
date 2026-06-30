using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Client;
using Client.RemoteConfig;
using DG.Tweening;
using Severex.RemoteConfig;
using Severex.Tools;
using Severex.Tools.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class GiftMenuButton : MonoBehaviour
{
    [SerializeField] private GameObject _badge;
    [SerializeField] private RectTransform _gift;
    [SerializeField] private RectTransform _blick1;
    [SerializeField] private RectTransform _blick2;
    [SerializeField] private RectTransform _blick3;
    [SerializeField] private RectTransform _blick4;
    [SerializeField] private RectTransform _blick5;
    [SerializeField] private TextMeshProUGUI _timer;
    [SerializeField] private GameObject _timerObject;
    
    [SerializeField] private Image _arrow;
    private List<int> _arrowsAngles = new List<int>
    {
        0,
        -90,
        -180,
        90
    };

    private int _indexArrowState;

    private const string PrefsKeyLastShopWindowOpen = "last_opened_show_time";
    private Sequence _animation;
    
    private Coroutine _timerCoroutine;
    private bool _isTimerWorked;
    
    
    

    private static DateTime LastOpenedShopWindowTime
    {
        get => PlayerPrefsExtensions.GetDate(PrefsKeyLastShopWindowOpen);
        set => PlayerPrefsExtensions.SetDate(PrefsKeyLastShopWindowOpen,value);
    }

    

    public static void UpdateLastOpenedShopWindowTime()
    {
        LastOpenedShopWindowTime = DateTime.Now.Date;
    }

    public void ResetStartScales()
    {
        _blick1.localScale = Vector3.one;
        _blick2.localScale = Vector3.one;
        _blick3.localScale = Vector3.one;
        _blick4.localScale = Vector3.one;
        _blick5.localScale = Vector3.one;
        _gift.localScale = Vector3.one;
        _gift.localRotation = Quaternion.Euler(new Vector3(0,0,0));
    }

    public void UpdateView()
    {
        gameObject.SetActive(RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.bonus_gift_enabled));
        if (LastOpenedShopWindowTime == DateTime.Now.Date)
        {
            _badge.SetActive(false);
           
        }
        else
        {
            _badge.SetActive(true);
        }
        _indexArrowState = 0;
        UpdateTimer();
        
        if (!RewardsAfterShopLogic.IsCanShowReward())
        {
            _isTimerWorked = true;
            if (_timerCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_timerCoroutine);
                _timerCoroutine = null;
            }
            _timerCoroutine = CoroutineManager.StartCoroutineStatic(UpdateTimerCoroutine());
            _timerObject.SetActive(true);
        }
        else
        {
            if (_timerCoroutine != null)
            {
                CoroutineManager.StopCoroutineStatic(_timerCoroutine);
                _timerCoroutine = null;
            }
            _timerObject.SetActive(false);
            _isTimerWorked = false;
        }
        if (_isTimerWorked)
        {
            _animation?.Kill(true);
            _animation = null;
            ResetStartScales();
        }
        else
        {
            ResetStartScales();
            _animation?.Kill(true);
            _animation = StarsAnimation();
        }
    }


    private IEnumerator UpdateTimerCoroutine()
    {
        while (_isTimerWorked)
        {
            yield return new WaitForSeconds(1);
            UpdateTimer();
        }
    }
    
    private void UpdateArrowRotate()
    {
        _arrow.transform.localRotation = Quaternion.Euler(0,0,_arrowsAngles[_indexArrowState]);
        _indexArrowState++;
        if (_indexArrowState > 3) _indexArrowState = 0;
    }
    private void UpdateTimer()
    {
        var futureTime = RewardsAfterShopLogic.CountRewardsForToday == 0
            ? RewardsAfterShopLogic.LastWatchedTime.Date.AddDays(1)
            : RewardsAfterShopLogic.LastWatchedTime.AddHours(1);
        
        var time = futureTime - DateTime.Now;
        if (time.TotalHours >= 1)
        {
            var text = string.Format(AppData.GetHoursFormat(), time.Hours, time.Minutes);
            _timer.text = text;
        }
        else
        {
            var text = string.Format(AppData.GetMinutesFormat(), time.Minutes, time.Seconds);
            _timer.text = text;
        }

        if (time.TotalHours < 1)
        {
            _arrow.transform.localRotation = Quaternion.Euler(0,0,-90);
        }
        else
        {
            UpdateArrowRotate();
        }
        if (time.TotalSeconds < 1)
        {
            _isTimerWorked = false;
            _timerObject.SetActive(false);
        }
    }

    private Sequence StarsAnimation()
    {
        var seq = DOTween.Sequence();

        seq.AppendInterval(4);
        
        
        seq.Append(_gift.DOScale(1.1f, 0.4f));
        seq.Append(_gift.DOLocalRotate(new Vector3(0, 0, 8), 0.1f));
        seq.Append(_gift.DOLocalRotate(new Vector3(0, 0, -8), 0.2f));
        seq.Append(_gift.DOLocalRotate(new Vector3(0, 0, 8), 0.2f));
        seq.Append(_gift.DOLocalRotate(new Vector3(0, 0, 0), 0.1f));
        seq.Append(_gift.DOScale(1f, 0.4f));

        seq.Append(ScaleAnimation(_blick1));
        seq.Join(ScaleAnimation(_blick3).SetDelay(0.2f));
        seq.Join(ScaleAnimation(_blick2).SetDelay(0.4f));
        seq.Join(ScaleAnimation(_blick4).SetDelay(0.4f));
        seq.Join(ScaleAnimation(_blick5).SetDelay(0.6f));
        
        
        

        seq.SetLoops(-1);
        
        return seq;
    }

    private Tween ScaleAnimation(RectTransform rectTransform)
    {
        var seq = DOTween.Sequence();

        seq.Append(rectTransform.DOScale(0, 0.5f));
        seq.Append(rectTransform.DOScale(1, 0.5f));
        seq.Append(rectTransform.DOScale(0, 0.5f));
        seq.Append(rectTransform.DOScale(1, 0.5f));
        
        return seq;
    }
}
