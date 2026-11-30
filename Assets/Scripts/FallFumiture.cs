using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class FallFumiture : MonoBehaviour
{
    [Header("Assign")]
    public Sprite FallSprite;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent<Player>(out Player player) || collision.gameObject.CompareTag("Player")) { return; }

        GetComponent<SpriteRenderer>().sprite = FallSprite;
        // Play Sound Here
        
    }
}
