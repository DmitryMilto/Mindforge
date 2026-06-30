using DG.Tweening;
using UnityEngine;

namespace Client.UI
{
    public class LevelProgressPanel : MonoBehaviour
    {
        [SerializeField] private ProgressToggle[] _toggles;
        [SerializeField] private float _stepDuration = 0.15f;
        [SerializeField] private float _maxScale = 1.3f;
        [SerializeField] private float _minScale = 0.9f;

        public int Count => _toggles.Length;

        public void SetActive(int id, bool active, bool state = true)
        {
            if (id >= _toggles.Length) return;

            _toggles[id].SetActive(active, state);
        }
        
        public Tween SetActiveAnimation(int id, bool active, bool state)
        {
            var sequence = DOTween.Sequence();

            if (id >= _toggles.Length) return sequence;

            sequence.Append(_toggles[id].transform.DOScale(_maxScale, _stepDuration));
            sequence.Append(_toggles[id].transform.DOScale(_minScale, _stepDuration));
            sequence.AppendCallback(() => SetActive(id, active, state));
            sequence.Append(_toggles[id].transform.DOScale(1f, _stepDuration));

            return sequence;
        }

        public void Dispose()
        {
            for (var i = 0; i < _toggles.Length; i++)
            {
                _toggles[i].Dispose();
            }
        }
    }
}