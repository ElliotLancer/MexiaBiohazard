using UnityEngine;

public class Crosshair : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    private Camera _cam;

    private void Start()
    {
        _cam = Camera.main;
        Cursor.visible = false;
    }
    private void Update()
    {
        Vector3 mousePos = _cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        transform.position = mousePos + offset;
    }
}
