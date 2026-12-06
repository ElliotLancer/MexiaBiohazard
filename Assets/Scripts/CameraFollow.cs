using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _speed = 4f;
    [SerializeField] private Vector2 _offset;
    private bool _canFollow = true;
    private void LateUpdate()
    {
        if (_target == null || !_canFollow)
            return;
        Vector3 targetPossition = new Vector3(_target.position.x * _offset.x, _offset.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPossition, _speed * Time.deltaTime);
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
