using UnityEngine;
using System.Collections;
public class DeathPanal : MonoBehaviour
{
    [SerializeField] private GameObject _deathPanel;
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private float _deathTimer;
    private void OnEnable()
    {
        _playerHealth.OnDeath += ShowPanel;
    }
    private void OnDisable()
    {
        _playerHealth.OnDeath -= ShowPanel;
    }
    private void ShowPanel()
    {
        StartCoroutine(ShowPanelRoutine());
    }
    private IEnumerator ShowPanelRoutine()
    {
        yield return new WaitForSeconds(_deathTimer);
        _deathPanel.SetActive(true);
    }
}
