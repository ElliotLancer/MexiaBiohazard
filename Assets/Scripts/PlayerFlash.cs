using System.Collections;
using UnityEngine;

public class PlayerFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] _sprites;
    [SerializeField] private float _flashTime;

    private Coroutine _flashRoutine;
    private Color _originalColor;
    private void Start()
    { 
        if (_sprites.Length > 0)
            _originalColor = _sprites[0].color;
    }
    public void Flash()
    {
        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashRoutine());
    }
    private IEnumerator FlashRoutine()
    {
        foreach (var sprite in _sprites)
        {
            sprite.color = Color.red;
        }

        yield return new WaitForSeconds(_flashTime);

        foreach (var sprite in _sprites)
        {
            sprite.color = _originalColor;
        }

        _flashRoutine = null;
    }
}
