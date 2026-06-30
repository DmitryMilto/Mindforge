using System;
using DG.Tweening;
using UnityEngine;

public class WhiteScreen : MonoBehaviour
{
    private static WhiteScreen _instance;

    public static WhiteScreen Instance => _instance;
    
    
    [SerializeField] private Canvas _canvas;
    [SerializeField] private CanvasGroup _canvasGroup;

    private bool _isOnClickScreenDetected;
    public static event Action OnScreenClick;
    
    
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(this);
        }
    }


    public void SetStateClickDetected(bool state)
    {
        _isOnClickScreenDetected = state;
    }
    private void Update()
    {
        if (_isOnClickScreenDetected && Input.GetMouseButtonDown(0))
        {
            OnScreenClick?.Invoke();
        }
    }
    

    public void Show(Action onEnd = null)
    {
        _canvas.enabled = true;
        _canvasGroup.alpha = 0;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;

        var seq = DOTween.Sequence();

        seq.Append(_canvasGroup.DOFade(1, 0.3f));
        seq.AppendCallback(() =>
        {
            onEnd?.Invoke();
        });
    }
    
    public void Hide(Action onEnd = null)
    {
        var seq = DOTween.Sequence();

        seq.Append(_canvasGroup.DOFade(0, 0.3f));
        seq.AppendCallback(() =>
        {
            _canvas.enabled = false;
            _canvasGroup.alpha = 0;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            onEnd?.Invoke();
        });
    }
}
