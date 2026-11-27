using UnityEngine;

public class InvisibleBlock : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Make the block visible when the player collides with it 
            spriteRenderer.enabled = true;
        }
    }
}
