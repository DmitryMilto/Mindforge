using Client;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardedChestsRewardItemView : MonoBehaviour
{
    public TextMeshProUGUI Counter;
    public Image Image;
    public CurrencyType CurrencyType;
    public RectTransform RectTransform;

    public void SetActive(bool setStatus)
    {
        gameObject.SetActive(setStatus);
    }
}