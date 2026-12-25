using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _camera;
    [SerializeField] private Transform _teleportPoint;
    [SerializeField] private Vector3 _cameraOffset;
    [SerializeField] private CameraFollow _camFollow;

    [SerializeField] private GameObject _enterPopup;
    [SerializeField] private float _popupHight;

    private GameObject _currentEnterPopup;
    private bool _isInZone;
    private void Start()
    {
        SetPopup();
    }
    private void Update() 
    {
        if (Input.GetKeyDown(KeyCode.E) && _isInZone)
        {
            _player.position = _teleportPoint.position;
            _camera.position = _cameraOffset;
            _camFollow.SetYOffset(_cameraOffset.y);
        }
        if (Input.GetKeyDown(KeyCode.O))
            SetPopup();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _isInZone = true;
            _currentEnterPopup.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _isInZone = false;
            _currentEnterPopup.SetActive(false);
        }
    }
    private void SetPopup()
    {
        Vector3 pos = new Vector3(transform.position.x, _popupHight, transform.position.z);
        _currentEnterPopup = Instantiate(_enterPopup, pos, Quaternion.identity);
    }
}
