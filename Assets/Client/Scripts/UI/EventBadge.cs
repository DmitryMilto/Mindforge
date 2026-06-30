using Client;
using Severex.Analytics;
using UnityEngine;
using UnityEngine.UI;


public class EventBadge : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Awake()
    {
        _button.onClick.AddListener(OnClickButton);
    }

    private void OnClickButton()
    {
        AnalyticsManager.GameMode = GameMode.Event;
    }
}
