using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _speed = 4f;
    [SerializeField] private Vector2 offset;
    private void LateUpdate()
    {
        if (_target == null)
            return;
        Vector3 targetPossition = new Vector3(_target.position.x * offset.x, _target.position.y * offset.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPossition, _speed * Time.deltaTime);
    }
}
