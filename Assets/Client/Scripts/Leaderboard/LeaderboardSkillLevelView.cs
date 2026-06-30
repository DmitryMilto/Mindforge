using UnityEngine;

namespace Client.Leaderboard
{
    public class LeaderboardSkillLevelView : MonoBehaviour
    {
        [SerializeField] private RectTransform _skillArrow;

        private readonly Vector3[] _skillArrowAngles =
        {
            new Vector3(0, 0, 83),
            new Vector3(0, 0, 62),
            new Vector3(0, 0, 42),
            new Vector3(0, 0, 20),
            new Vector3(0, 0, 0),
            new Vector3(0, 0, -21),
            new Vector3(0, 0, -42),
            new Vector3(0, 0, -62),
            new Vector3(0, 0, -83),
        };

        public void Initialize(int leagueId)
        {
            if (leagueId >= _skillArrowAngles.Length)
            {
                leagueId = _skillArrowAngles.Length - 1;
            }

            _skillArrow.eulerAngles = _skillArrowAngles[leagueId];
        }
    }
}