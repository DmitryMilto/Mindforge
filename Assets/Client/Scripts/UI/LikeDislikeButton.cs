using System;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    [RequireComponent(typeof(Button))]
    public class LikeDislikeButton : MonoBehaviour
    {
        public enum State
        {
            Normal,
            Pressed,
            Disabled
        }

        [SerializeField] private Button _button;
        [SerializeField] private Graphic[] _graphics;

        [SerializeField] private StateColorDictionarySerializable _stateColorDictionary =
            new StateColorDictionarySerializable
            {
                {State.Normal, Color.white},
                {State.Pressed, Color.white},
                {State.Disabled, Color.white},
            };

        public State CurrentState { get; private set; }

        public bool Interactable
        {
            get => _button.interactable;
            set => _button.interactable = value;
        }

        private Action _onClick;

        private void Start()
        {
            _button.onClick.AddListener(OnClick);
        }

        public void AddListener(Action onClick)
        {
            _onClick = onClick;
        }

        private void OnClick()
        {
            _onClick?.Invoke();
        }

        public void SetState(State state)
        {
            CurrentState = state;
            for (var i = 0; i < _graphics.Length; i++)
            {
                _graphics[i].color = _stateColorDictionary[state];
            }
        }

        public void Dispose()
        {
            _onClick = null;
            SetState(State.Normal);
            Interactable = true;
        }

        private void OnValidate()
        {
            if (_button == null) _button = GetComponent<Button>();
        }

        [Serializable]
        public class StateColorDictionarySerializable : UnitySerializedDictionary<State, Color> { }
    }
}