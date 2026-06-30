using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using Object = UnityEngine.Object;
using Sequence = DG.Tweening.Sequence;

public class MovableAdditionalItem : MonoBehaviour
{
    [SerializeField] private RectTransform _movableRect;
    [SerializeField] private CanvasGroup _canvasGroup;
    
    private GameObject _movableItem;

    private Object _copyObject;
    
    private Component _movableItemType;
    private RectTransform _movableItemRect;

    public RectTransform GetRectTransform => _movableRect;
    public Object GetCopyObject => _copyObject;
    
    private T CreateCopyOfItem<T>(T item, RectTransform rect) where T : Object{
        var copyElement = Instantiate(item, gameObject.transform, true);
        
        _movableItemRect = copyElement.GetComponent<RectTransform>();
        
        _movableItemRect.localRotation = rect.localRotation;
        _movableItemRect.localScale = rect.localScale;
        _movableItemRect.sizeDelta = rect.sizeDelta;
        _movableItemRect.anchorMin = new Vector2(0.5f, 0.5f);
        _movableItemRect.anchorMax =  new Vector2(0.5f, 0.5f);
        _movableItemRect.anchoredPosition = Vector2.zero;
        
        return copyElement;
    }
    
    public void InitializeNewItem<T>(RectTransform rect, T itemType) where T : Object{
        // _movableItemType = typeof(T);
        _movableItemRect = rect;
        _movableItem = rect.gameObject;

        _copyObject = CreateCopyOfItem(itemType, rect);
        
        if(_movableItemRect != null){
            UpdateRect(rect);
            _movableItem = _copyObject.GameObject();
        }

        _canvasGroup.alpha = 0;
    }

    private void UpdateRect(RectTransform rectTransform){
        // _movableRect.anchoredPosition = _movableItemRectPos;
        _movableRect.localRotation = _movableItemRect.rotation;
        _movableRect.localScale = _movableItemRect.localScale;
        _movableRect.sizeDelta = _movableItemRect.sizeDelta;

        _movableRect.pivot = new Vector2(0.5f, 0.5f);

        _movableRect.position = rectTransform.position; //+ new Vector3(_movableItemRectPos.x, _movableItemRectPos.y);
    }

    public void DespawnItem(){
        _movableItemRect = null;
        _movableItemType = null;
        _copyObject = null;
        
        Destroy(_movableItem.gameObject);
    }

    public Sequence CanvasFadeItem(float endValue, float duration){
        var sequence = DOTween.Sequence();
        
        sequence.Append(_canvasGroup.DOFade(endValue, duration));

        return sequence;
    }

    public Sequence ScaleMovementItem(float endValue, float duration, Ease param = Ease.InQuad){
        var sequence = DOTween.Sequence();
        
        sequence.Append(_movableRect.DOScale(endValue, duration).SetEase(param));

        return sequence;
    }

    public Sequence MoveItem(Vector3 endValue, float duration, Ease param = Ease.InQuad){
        var sequence = DOTween.Sequence();
        
        sequence.Append(_movableRect.DOMove(endValue, duration).SetEase(param));

        return sequence;
    }

    public Sequence RotateMovementItem(Vector3 endValue, float duration, Ease param = Ease.Linear){
        var sequence = DOTween.Sequence();

        _movableRect.DORotate(Vector3.zero, duration).SetEase(param);
        
        return sequence;
    }
    
    public Sequence StartItemFlyMovement(Vector2 endPos, float duration = 0.3f, Action endCallback = null){
        var sequence = DOTween.Sequence();

        sequence.Append(CanvasFadeItem(1f, 0.0f));
        sequence.Join(ScaleMovementItem(1.2f, 0.15f));
        sequence.Append(ScaleMovementItem(1.0f, 0.15f));
        
        sequence.Join(MoveItem(endPos, duration));
        sequence.Join(RotateMovementItem(Vector3.zero, duration));
        sequence.Join(ScaleMovementItem(1f, duration));
        
        sequence.AppendCallback(() => endCallback?.Invoke());
        
        sequence.Append(CanvasFadeItem(0f, 0.15f));
        
        return sequence;
    }

    public Sequence DeltaSizeMovement(Vector2 endDeltaSize, float duration = 0.3f, Ease param = Ease.InQuad){
        var sequence = DOTween.Sequence();

        sequence.Append(_movableRect.DOSizeDelta(endDeltaSize, duration).SetEase(param));
        
        return sequence;
    }
}
