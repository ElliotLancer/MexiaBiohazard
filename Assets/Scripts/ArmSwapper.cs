using UnityEngine;

public class ArmSwapper : MonoBehaviour
{
    [SerializeField] private GameObject _aliveArm;
    [SerializeField] private GameObject _aliveBackArm;
    [SerializeField] private GameObject _deadArm;
    [SerializeField] private GameObject _deadBackArm;
    [SerializeField] private GameObject _weapon;
    [SerializeField] private GameObject _backLeg_1;
    [SerializeField] private GameObject _backLeg_2;
    [SerializeField] private SpriteRenderer _renderer;
    private int _deadSortingOrder = 7;
    private void Awake()
    {
        SwapToAlive();
    }
    public void SwapToDead()
    {
        _aliveArm.SetActive(false);
        _aliveBackArm.SetActive(false);
        _deadArm.SetActive(true);
        _deadBackArm.SetActive(true);
        _backLeg_1.SetActive(false);
        _backLeg_2.SetActive(false);

        _weapon.transform.SetParent(null);
        _renderer.sortingOrder = _deadSortingOrder;
    }
    public void SwapToAlive()
    {
        _aliveArm.SetActive(true);
        _aliveBackArm.SetActive(true);
        _deadArm.SetActive(false);
        _deadBackArm.SetActive(false);
    }
}
