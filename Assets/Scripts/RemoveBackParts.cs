using UnityEngine;

public class RemoveBackParts : MonoBehaviour, IEnemyDeathHandler
{
    [SerializeField] GameObject[] _backParts;

    public void OnDeath()
    {
        foreach(GameObject backPart in _backParts)
        {
            backPart.SetActive(false);
        }
    }
}
