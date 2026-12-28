using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _speed = 4f;
    [SerializeField] private Vector2 _offset;
    private bool _canFollow = true;
    private Vector3 _velocity;
    private void LateUpdate()
    {
        if (_target == null || !_canFollow)
            return;

        Vector3 targetPosition = new Vector3(
            _target.position.x * _offset.x,
            _offset.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref _velocity,
            1f / _speed
        );
    }
    public void SetYOffset(float value)
    {
        _offset.y = value;
    }
    public void SetCanFollow(bool pred)
    {
        _canFollow = pred;
    }
}
