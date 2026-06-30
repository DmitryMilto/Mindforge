using Client.RemoteConfig;
using DG.Tweening;
using Severex.RemoteConfig;
using UnityEngine;

public class HalloweenObject : MonoBehaviour
{
    [SerializeField] private CanvasGroup _canvasGroup;

    private bool _enabled;
    private Sequence _sequence;
    private void Start()
    {
        _enabled = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.halloween_enabled);
        gameObject.SetActive(_enabled);
        _canvasGroup.alpha = _enabled ? 1 : 0;
        RemoteConfigManager<RemoteKey>.OnFetchComplete += OnFetchComplete;
    }

    public void ForceEnable()
    {
        gameObject.SetActive(true);
    }
    
    public void ForceDisable()
    {
        gameObject.SetActive(false);
    }

    private void OnFetchComplete(bool res)
    {
        if (res)
        {
            var newEnabled = RemoteConfigManager<RemoteKey>.GetBool(RemoteKey.halloween_enabled);
            if (newEnabled != _enabled)
            {
                gameObject.SetActive(true);
                
                if (newEnabled)
                {
                    ShowAnimation();
                }
                else
                {
                    HideAnimation();
                }
            }
        }
    }

    private void ShowAnimation()
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(_canvasGroup.DOFade(1, 0.4f));
    }
    
    private void HideAnimation()
    {
        _sequence = DOTween.Sequence();

        _sequence.Append(_canvasGroup.DOFade(0, 0.4f));
    }

    private void OnDestroy()
    {
        RemoteConfigManager<RemoteKey>.OnFetchComplete -= OnFetchComplete;
        _sequence?.Kill(true);
    }

   
}
