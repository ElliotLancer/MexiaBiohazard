using UnityEngine;
public class Kill : MonoBehaviour
{
    [SerializeField] private PlayerHealth _health;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && _health != null)
        {
            _health.Die();
        }
    }
}
