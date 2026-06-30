using System;
using System.Collections.Generic;
using System.Linq;
using Client.RemoteConfig;
using Client.UI;
using Client.Windows;
using DG.Tweening;
using Severex.RemoteConfig;
using Severex.Tools;
using Severex.Tools.Extensions;
using Severex.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Leaderboard
{
    public class LeaderboardView : MonoBehaviour, IAutoInjectable
    {
        [Inject] public  WindowsManager _windowsManager;
        
        [Header("Top Panel:")]
        [SerializeField] private Button _infoButton;
        [SerializeField] private TextMeshProUGUI _leagueName;
        [SerializeField] private TextMeshProUGUI _leadearboardDateTxt;
        [SerializeField] private Image _leaguePanelBg;
        [SerializeField] private LeaderboardSkillLevelView _skillLevelView;

        [Header("Content:")]
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private List<LeaderboardItemView> _itemViews;


        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _content;

        [SerializeField] private Image _skillLevelsImage;
        [SerializeField] private Sprite _defaultIcon;
        [SerializeField] private Sprite _loveIcon;
        
        private const int _distanceFor2Parent = 369;
        private const int _countFor1Parent = 3;
        private const int _distanceFor3Parent = 738;
        private const int _countFor2Parent = 3;
        private const int _distanceFor4Parent = 1191;
        private const int _countFor3Parent = 4;
        private const float DurationAnimation = 0.8f;
        
        private int _playerPosition;
        private Action _onInfoClick;

        public void Initialize(LeaderboardInfo leaderboardInfo,Action onInfoClick)
        {
            _skillLevelsImage.sprite = _defaultIcon;
            

            var userInfos = new List<LeaderboardInfo.UserInfo>(leaderboardInfo.UserInfos);
            
            var playerInfo = userInfos.First(info => info.IsPlayer == 1);

            userInfos.Sort(ComparisonByScoreAndPlayer);
            userInfos.Reverse();

            for (var i = 0; i < userInfos.Count; i++)
            {
                var userInfo = userInfos[i];
                _itemViews[i].Initialize(i + 1, userInfo.NickName, userInfo.Score);
                DDebug.Log($"[{this}] : Initialize : {userInfo.NickName}");
                if (userInfo == playerInfo)
                {
                    _itemViews[i].Select(true);
                    _playerPosition = i + 1;
                    
                }
            }
            
            _skillLevelView.Initialize(leaderboardInfo.LeagueId);
            _leagueName.text = string.Format(GameConstants.LeagueNameKeyTemplate, leaderboardInfo.LeagueId).Translate();
            _leadearboardDateTxt.text = $"{leaderboardInfo.StartDateTime.ToString("dd.MM")} - {leaderboardInfo.StartDateTime.AddDays(7).ToString("dd.MM")}";
            _leaguePanelBg.color = GameConstants.GameColors.Leagues[leaderboardInfo.LeagueId];

            _infoButton.onClick.RemoveAllListeners();
            _infoButton.onClick.AddListener(OnClickInfoButton);
            _onInfoClick = onInfoClick;

        }

        public Sequence GetAutoScrollAnimation()
        {
            var delta = GetPositionOfPlayer(_playerPosition);
            var seq = DOTween.Sequence();
            seq.Append(_content.DOAnchorPosY(delta, DurationAnimation));

            return seq;
        }

        private float GetPositionOfPlayer(int positionIndex)// positionIndex from 1 to 20
        {
            var obj = _itemViews[positionIndex - 1].transform as RectTransform;
            var centerOfViewport = _viewport.rect.height / 2f;
            var halfOfCell = obj.rect.height / 2;
            var needPosition = 0f;
            var maxPosition = _content.rect.height - _viewport.rect.height;
            if (maxPosition <= 0) return -1; // content less than viewport
            if (positionIndex <= _countFor1Parent)
            {
                needPosition = Math.Abs(obj.anchoredPosition.y) - centerOfViewport + halfOfCell;
                needPosition = Math.Max(0, needPosition);
                return Math.Min(needPosition,maxPosition);
            }

            if (positionIndex <= _countFor1Parent + _countFor2Parent)
            {
                needPosition = _distanceFor2Parent + Math.Abs(obj.anchoredPosition.y) - centerOfViewport + halfOfCell;
                needPosition = Math.Max(0, needPosition);
                return Math.Min(needPosition,maxPosition);
            }
            
            if (positionIndex <= _countFor1Parent + _countFor2Parent + _countFor3Parent)
            {
                needPosition = _distanceFor3Parent + Math.Abs(obj.anchoredPosition.y) - centerOfViewport + halfOfCell;
                needPosition = Math.Max(0, needPosition);
                return Math.Min(needPosition,maxPosition);
            }
            
            
            needPosition = _distanceFor4Parent + Math.Abs(obj.anchoredPosition.y) - centerOfViewport + halfOfCell;
            needPosition = Math.Max(0, needPosition);
            return Math.Min(needPosition,maxPosition);
        }
        
        private int ComparisonByScoreAndPlayer(LeaderboardInfo.UserInfo x, LeaderboardInfo.UserInfo y)
        {
            if (ReferenceEquals(null, x)) return -1;
            if (ReferenceEquals(null, y)) return 1;
            if (x.Score > y.Score) return 1;
            if (x.Score == y.Score) return x.IsPlayer.CompareTo(y.IsPlayer);
            if (x.Score < y.Score) return -1;
            return 0;
        }
        
        private void OnClickInfoButton()
        {
            _onInfoClick?.Invoke();
        }

        public void Dispose()
        {
            for (var i = 0; i < _itemViews.Count; i++)
            {
                _itemViews[i].Dispose();
            }
            _scrollRect.normalizedPosition = new Vector2(0, 1);
        }
    }
}