using System;
using Client.Leaderboard;
using Severex.Analytics;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Windows
{
    public class LeaderboardMapWindow : BaseWindowAnimatedMultiple
    {
        [Inject] public LeaderboardManager _leaderboardManager;

        [SerializeField] private StarsPanel _starsPanel;

        [SerializeField] private LeaderboardMapView _leaderboardMapView;

        [SerializeField] private Button _backButton;
        private Action _onBackBtn;


        private void Start()
        {

            _backButton.onClick.AddListener(() =>
            {
                _onBackBtn?.Invoke();
            });
        }
        public void Initialize(Action onBackBtn)
        {
            _onBackBtn = onBackBtn;
            
            
            _leaderboardMapView.Initialize(_leaderboardManager.LeaderboardInfo);
        }


        public override void OnStartShow()
        {
            base.OnStartShow();
            _starsPanel.OnActivate();
            
            AnalyticsManager.SkillLevelsShow();
        }

        public override void OnHided()
        {
            base.OnHided();

            _starsPanel.OnDeactivate();
            _leaderboardMapView.Dispose();
        }
    }
}