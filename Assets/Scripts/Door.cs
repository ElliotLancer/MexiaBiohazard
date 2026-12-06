using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _camera;
    [SerializeField] private Transform _teleportPoint;
    [SerializeField] private Vector3 _cameraOffset;
    [SerializeField] private CameraFollow _camFollow;

    [SerializeField] private Rigidbody2D _rb;
    private bool _isInZone;
    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.E) && _isInZone)
        {
            _player.position = _teleportPoint.position;
            _camera.position = _cameraOffset;
            _camFollow.SetYOffset(_cameraOffset.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _isInZone = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _isInZone = false;
        }
    }
}
