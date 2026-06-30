using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MovableAdditionalItemController : MonoBehaviour
{
    [SerializeField] private RectTransform _container;

    [Header("Prefab Variant")] 
    [SerializeField] private MovableAdditionalItem _movableItemPrefab;
    
    [SerializeField] private List<MovableAdditionalItem> _poolMovableItems;

    private List<MovableAdditionalItem> _currentMovableItems;
    
#region CreateItem

    private MovableAdditionalItem AddToPoolNewItem(){
        var newElement = GameObject.Instantiate(_movableItemPrefab, _container);

        _poolMovableItems ??= new List<MovableAdditionalItem>(10);
        _poolMovableItems.Add(newElement);

        return newElement;
    }

    private void RemoveFromPoolItem(MovableAdditionalItem item){
        if(_poolMovableItems != null && _poolMovableItems.Count > 0 && _poolMovableItems.Contains(item)){
            _poolMovableItems?.Remove(item);
            Destroy(item.gameObject);
        }
    }

    private MovableAdditionalItem SpawnMovableItem(){
        _currentMovableItems ??= new List<MovableAdditionalItem>(10);

        var spawnedItem = _poolMovableItems.FirstOrDefault(item => !_currentMovableItems.Contains(item));

        if(spawnedItem == null){
            var newItem = AddToPoolNewItem();
            spawnedItem = newItem;
        }
        
        _currentMovableItems.Add(spawnedItem);
        
        spawnedItem.gameObject.SetActive(true);

        return spawnedItem;
    }

    public void DespawnMovableItem(MovableAdditionalItem item){
        if(_currentMovableItems != null && _currentMovableItems.Count > 0 && _currentMovableItems.Contains(item)){
            item.transform.SetParent(_container);
            item.DespawnItem();
            item.gameObject.SetActive(false);
            _currentMovableItems.Remove(item);   
        }
    }

    private void DespawnMovableItems(){
        if(_currentMovableItems != null && _currentMovableItems.Count > 0){
            var despawnList = _currentMovableItems.ToList();
            foreach(var item in despawnList){
                DespawnMovableItem(item);
            }
        }
    }
    
#endregion

    public List<MovableAdditionalItem> InitializeMovableItems<T>(List<(RectTransform, T)> updateItems, bool despawnLast = false) where T : Object{
        if(updateItems != null && updateItems.Count > 0){
            if(despawnLast) DespawnMovableItems();
            
            var newMovableItems = new List<MovableAdditionalItem>(updateItems.Count); 
            for (int i = 0; i < updateItems.Count; i++){
                var newElement = SpawnMovableItem();
                newElement.InitializeNewItem(updateItems[i].Item1, updateItems[i].Item2);
                newMovableItems.Add(newElement);
            }

            return newMovableItems;
        }

        return null;
    }
}
