using Client.Leaderboard;
using Client.RemoteConfig;
using DG.Tweening;
using Severex.RemoteConfig;
using Severex.Tabs;
using Severex.Tools;
using Severex.Windows;
using UnityEngine;
using VContainer;

namespace Client.Windows
{
    public class LeaderboardMainWindow : BaseWindowAnimatedMultiple
    {
        [Inject] public LeaderboardManager _leaderboardManager;
        [Inject] public WindowsManager _windowsManagerTemp;

        [Header("Content:")] [SerializeField] private LeaderboardView _leaderboardView;
        
        private Sequence _autoScrollAnimation;

        public void Initialize()
        {
            _leaderboardView.Initialize(_leaderboardManager.LeaderboardInfo, OpenLeaderboardMapWindow);
        }

        private void OpenLeaderboardMapWindow()
        {
            var menuWnd = _windowsManagerTemp.GetWindow<MainMenuWindow>();
            menuWnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Left, Side.Left);
            menuWnd.Close();
            var wnd = _windowsManagerTemp.GetWindow<LeaderboardMapWindow>();
            wnd.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Right);
            wnd.Initialize(() =>
            {
                var wnd1 = _windowsManagerTemp.GetWindow<LeaderboardMapWindow>();
                wnd1.PreInitializeAnimation(AnimationWindowType.pos, Side.Right, Side.Right);


                var leaderboardMainWindow = _windowsManagerTemp.GetWindow<MainMenuWindow>();
                leaderboardMainWindow.PreInitializeAnimation(AnimationWindowType.pos, Side.Left, Side.Left);
                leaderboardMainWindow.SilentChangeTab(Tabs.Challenge);

                wnd1.Close();
                _windowsManagerTemp.ShowWindow(leaderboardMainWindow);
            });
            _windowsManagerTemp.ShowWindow(wnd);
        }

        public override void OnHided()
        {
            base.OnHided();

            _leaderboardView.Dispose();
        }

        public override void OnShowed()
        {
            var seq = DOTween.Sequence();
            seq.Append(_leaderboardView.GetAutoScrollAnimation());
            seq.AppendCallback(() => { base.OnShowed(); });
        }

        public void TurnOnContentCanvasGroup()
        {
            if (_contentCanvasGroup != null) _contentCanvasGroup.blocksRaycasts = true;
        }
    }
}