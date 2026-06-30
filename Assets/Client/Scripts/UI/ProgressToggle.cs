using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class ProgressToggle : MonoBehaviour
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private ASwitcher _switcher;
        
        [SerializeField] public Image Icon;

        public void SetActive(bool active, bool state)
        {
            _toggle.isOn = active;
            _switcher.SetState(state);
        }

        public void Dispose()
        {
            SetActive(false, true);
        }
    }
}