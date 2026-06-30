using Client.UI;
using MiniGames;
using UnityEngine;

namespace Client.Scripts.UI
{
    public class CategoryDrumButton : ACategoryButton
    {
        [SerializeField] private MGSlotDrum _drum;

        public MGSlotDrum Drum => _drum;
    }
}