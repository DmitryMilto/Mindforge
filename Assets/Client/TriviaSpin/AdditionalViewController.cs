using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AdditionalViewController : MonoBehaviour
{
    public static AdditionalViewController Instance;
    
    [SerializeField] private MovableAdditionalItemController _movableAdditionalItemController;

    [Header("End Anim poses")]
    [SerializeField] private List<AdditionalAnimationPos> _additionalAnimationPosList;

    public MovableAdditionalItemController MovableAdditionalItemController => _movableAdditionalItemController;
    public List<AdditionalAnimationPos> AdditionalAnimationPosList => _additionalAnimationPosList;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    public void InitializeByField(RectTransform centerView)
    {
        _additionalAnimationPosList.Add(new AdditionalAnimationPos() 
            {AddAnimPosName = "gameplay_center", AddAnimRects = new List<RectTransform>(1) {centerView}});
    }
    
    public void InitializeByTutorialField(RectTransform centerView)
    {
        _additionalAnimationPosList.Add(new AdditionalAnimationPos() 
            {AddAnimPosName = "tutorial_gameplay_center", AddAnimRects = new List<RectTransform>(1){centerView}});
    }

    public void DisposeField()
    {
        var centerFieldView = 
            _additionalAnimationPosList.FirstOrDefault(view => view.AddAnimPosName == "gameplay_center");
        if(centerFieldView != null) _additionalAnimationPosList.Remove(centerFieldView);
    }
    
    public void DisposeTutorialField()
    {
        var centerFieldView = 
            _additionalAnimationPosList.FirstOrDefault(view => view.AddAnimPosName == "tutorial_gameplay_center");
        if(centerFieldView != null) _additionalAnimationPosList.Remove(centerFieldView);
    }
}

[Serializable]
public class AdditionalAnimationPos
{
    public string AddAnimPosName;
    public List<RectTransform> AddAnimRects;
}
