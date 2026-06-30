using DG.Tweening;
using UnityEngine;

public abstract class ABrainAnimation : MonoBehaviour
{
    protected Sequence _animation; 
    
    public virtual void StartAnimation()
    {
    }

    public virtual void StopAnimation()
    {
        _animation?.Kill(true);
    }

    public virtual void PrepareAnimation()
    {
        
    }
    
#if UNITY_EDITOR
    
    // Runtime only
    [ContextMenu("Test animation")]
    public void TestAnimation()
    {
        StopAnimation();
        PrepareAnimation();
        StartAnimation();
    }
    
#endif
}
