using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MiniGames
{
    public class MGSlotDrum : MonoBehaviour
    {
        // [Inject] private readonly SignalBus _signalBus;

        [SerializeField] private MGSlotElement _prefab;
        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _content;

        private int _drumId;
        private List<string> _drumInfo;
        private DynamicList<MGSlotElement> _dynamicList;
        private List<MGSlotElement> _elements = new List<MGSlotElement>();

        private const int POOL_SIZE = 5;
        private const int ELEMENT_SIZE = 192;
        private const int MAX_ROLL = 5;

        private Tween _spinTween;
        private float _startAnchored;
        private int _startIndex;
        private float _top;
        private float _bot;
        private int _spinResultIndex = 0;

        #region Public

        public void Init(int drumId, List<string> drumInfo, Func<string, Texture2D> getSpriteById)
        {
            _drumId = drumId;
            _drumInfo = drumInfo;

            if (_elements.Count == 0)
            {
                for (int i = 0; i < POOL_SIZE; i++)
                {
                    var item = Instantiate(_prefab, _content);
                    var rectTransform = item.transform as RectTransform;
                    item.OnChangeView += index =>
                    {
                        var trueIndex = index % _drumInfo.Count;
                        item.Init(getSpriteById(_drumInfo[trueIndex]));
                        rectTransform.SetAnchorPositionY(-index * ELEMENT_SIZE);
                    };
                    _elements.Add(item);
                }
            }

            _startIndex = _drumInfo.Count * (MAX_ROLL - 1);
            _startAnchored = 1f * ELEMENT_SIZE * _startIndex;

            _content.SetHeightDelta(_drumInfo.Count * MAX_ROLL * ELEMENT_SIZE);
            _content.SetAnchorPositionY(_startAnchored);

            _dynamicList = new DynamicList<MGSlotElement>(_elements, _drumInfo.Count * MAX_ROLL);
            _dynamicList.Initialize(_startIndex);

            _bot = ELEMENT_SIZE + _startAnchored;
            _top = POOL_SIZE * ELEMENT_SIZE - _viewport.rect.height - ELEMENT_SIZE + _startAnchored;
        }

        public void UpdateView()
        {
            _dynamicList.UpdateViews();
        }

        public MGSlotElement GetElement(int index)
        {
            return _elements.FirstOrDefault(element => element.CurrentIndex == index);
        }

        public int Spin(Action endCallback, int wantResult = -1)
        {
            _spinTween?.Kill();
            _content.SetAnchorPositionY(_startAnchored);
            _dynamicList.Initialize(_startIndex);
            _bot = ELEMENT_SIZE + _startAnchored;
            _top = POOL_SIZE * ELEMENT_SIZE - _viewport.rect.height - ELEMENT_SIZE + _startAnchored;

            if (wantResult < 0) _spinResultIndex = Random.Range(0, _drumInfo.Count);
            else _spinResultIndex = wantResult;

            float anchoredPosition = _spinResultIndex * ELEMENT_SIZE;

            _spinTween = _content.DOAnchorPosY(anchoredPosition, _drumId + 2).SetEase(Ease.OutFlash)
                .OnUpdate(OnScroll).OnComplete(endCallback.Invoke);

            return _spinResultIndex;
        }

        public void Complete()
        {
            _spinTween?.Kill(true);
        }

        #endregion Public

        // #region Unity
        //
        // private void Start()
        // {
        //     _signalBus.Subscribe<ApplicationPause>(OnAppPause);
        //     _signalBus.Subscribe<ApplicationUnpause>(OnAppUnpause);
        // }
        //
        // private void OnDestroy()
        // {
        //     _signalBus.TryUnsubscribe<ApplicationPause>(OnAppPause);
        //     _signalBus.TryUnsubscribe<ApplicationUnpause>(OnAppUnpause);
        // }
        //
        // #endregion Unity

        private void OnAppPause()
        {
            _spinTween?.Pause();
        }

        private void OnAppUnpause()
        {
            _spinTween?.Play();
        }

        private void OnScroll()
        {
            while (_content.anchoredPosition.y > _top)
            {
                if (_dynamicList.FromStartToEnd())
                {
                    _top += ELEMENT_SIZE;
                    _bot += ELEMENT_SIZE;
                }
                else
                {
                    break;
                }
            }

            while (_content.anchoredPosition.y < _bot)
            {
                if (_dynamicList.FromEndToStart())
                {
                    _bot -= ELEMENT_SIZE;
                    _top -= ELEMENT_SIZE;
                }
                else
                {
                    break;
                }
            }
        }
    }
}