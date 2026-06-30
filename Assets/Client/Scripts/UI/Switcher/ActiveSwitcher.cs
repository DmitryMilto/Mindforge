using UnityEngine;

namespace Client.UI
{
    public class ActiveSwitcher : ASwitcher
    {
        [SerializeField] private GameObject[] _gameObjects;

        protected override void OnSwitched()
        {
            for (var i = 0; i < _gameObjects.Length; i++)
            {
                _gameObjects[i].SetActive(_isActive);
            }
        }
    }
}