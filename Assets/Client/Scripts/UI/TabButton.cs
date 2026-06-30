using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI
{
    public class TabButton : Button
    {
        [SerializeField] private TextMeshProUGUI _buttonTitle;
        [SerializeField] private Graphic _bg;
        [SerializeField] private GameObject _shadow;
        [SerializeField] private AButtonBadge _badge;

        [SerializeField] private Color _normalTextColor;
        [SerializeField] private Color _highlightedTextColor;
        [SerializeField] private Color _disabledTextColor;
        [SerializeField] private Color _normalBgColor;
        [SerializeField] private Color _highlightedBgColor;
        [SerializeField] private Color _disabledBgColor;

        private bool _activeTab = false;
        private bool _lockTab = false;

        public bool ActiveTab
        {
            get { return _activeTab; }
            set
            {
                _activeTab = value;
                UpdateState();
            }
        }
        
        public bool LockTab
        {
            get { return _lockTab; }
            set
            {
                _lockTab = value;
                UpdateState();
            }
        }

        public void UpdateState()
        {
            if (LockTab)
            {
                interactable = false;
                DoStateTransition(SelectionState.Disabled, true);
                _shadow.gameObject.SetActive(false);
                return;
            }
            else
            {
                interactable = true;
            }
            
            if (ActiveTab)
            {
                DoStateTransition(SelectionState.Highlighted, true);
                _shadow.gameObject.SetActive(true);
                _badge?.DisableBadge();
            }
            else
            {
                DoStateTransition(SelectionState.Normal, true);
                _shadow.gameObject.SetActive(false);
            }
                
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (state == SelectionState.Disabled)
            {
                base.DoStateTransition(state, instant);

                UpdateColors(state);
                return;
            }
            
            if (state != SelectionState.Pressed)
            {
                if (ActiveTab)
                    state = SelectionState.Highlighted;
                else
                    state = SelectionState.Normal;
            }

            base.DoStateTransition(state, instant);

            UpdateColors(state);
        }

        public void UpdateColors()
        {
            if (ActiveTab)
                UpdateColors(SelectionState.Highlighted);
            else
                UpdateColors(SelectionState.Normal);
        }

        private void UpdateColors(SelectionState state)
        {
            var color = _buttonTitle.color;
            var iconColor = _bg?.color ?? Color.clear;
            switch (state)
            {
                case SelectionState.Highlighted:
                    color = _highlightedTextColor;
                    iconColor = _highlightedBgColor;
                    break;
                case SelectionState.Normal:
                    color = _normalTextColor;
                    iconColor = _normalBgColor;
                    break;
                case SelectionState.Disabled:
                    color = _disabledTextColor;
                    iconColor = _disabledBgColor;
                    break;
            }

            _buttonTitle.color = color;
            if (_bg != null)
            {
                _bg.color = iconColor;
            }
            
        }
    }
}