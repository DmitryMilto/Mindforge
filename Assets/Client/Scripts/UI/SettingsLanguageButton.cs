using Severex.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class SettingsLanguageButton : SettingsButton
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private GameObject _selector;


        public void Initialize(string title)
        {
            //DDebug.Log($"[{this}] : Initialize : {title}");
            //Если новая добавленная кнопка не сетапится в первый раз
            //а только после переоткрытия окна настроек, там еще на каждой кнопке 
            //компонент локализации висит - было до меня, прост на будущее кому нить
            
            _title.text = title;
        }

        public void Select(bool active)
        {
            if (_selector == null) return;
            
            _selector.SetActive(active);
        }

        public void Dispose()
        {
            _title.text = string.Empty;
            Select(false);
        }
    }
}