using UnityEngine;

public class RemoveBackParts : MonoBehaviour, IEnemyDeathHandler
{
    [SerializeField] private GameObject[] _objectsToDisable;
    public void OnDeath()
    {
        foreach(GameObject backPart in _objectsToDisable)
        {
            if (backPart == null)
                continue;

            backPart.SetActive(false);
        }
    }
}
