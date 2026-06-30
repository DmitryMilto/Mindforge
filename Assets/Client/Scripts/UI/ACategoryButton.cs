using System;
using Client.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public abstract class ACategoryButton : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI _title;
        [SerializeField] protected Button _button;
        [SerializeField] protected Graphic _shadow;
        
        public void Initialize(CategoryInfo categoryInfo, Action<CategoryInfo> onClick)
        {
            _button.onClick.AddListener(() => onClick?.Invoke(categoryInfo));
        }

        public virtual void Dispose()
        {
            _title.text = string.Empty;
            _button.onClick.RemoveAllListeners();
        }
    }
}