using System;
using DG.Tweening;
using UnityEngine;

public class ShineRotator : MonoBehaviour
{
    [SerializeField] private RectTransform _transform;
    [SerializeField] private float _duration = 20;

    private readonly Vector3 _angle = new Vector3(0, 0, -360);

    public void Play()
    {
        _transform.DORotate(_angle, _duration, RotateMode.FastBeyond360).SetLoops(int.MaxValue, LoopType.Restart).SetEase(Ease.Linear);
    }

    public void Stop()
    {
        _transform.DOKill();
    }

    private void Reset()
    {
        _transform = GetComponent<RectTransform>();
    }
}