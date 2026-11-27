using UnityEngine;

public class Wind : MonoBehaviour
{
    [SerializeField] private Vector2 zoneSize = new Vector2(3f, 10f);
    [SerializeField] private Vector2 zoneOffset = new Vector2(0f, 5f);
    [SerializeField] private LayerMask playerLayer;

    [Header("Wind Effect")]
    [SerializeField] private float targetVerticalSpeed = 0f;  // 0 = hover, >0 = slowly rise
    [SerializeField] private float acceleration = 40f;        // how quickly it takes over

    private void FixedUpdate()
    {
        Vector2 center = (Vector2)transform.position + zoneOffset;
        Collider2D hit = Physics2D.OverlapBox(center, zoneSize, 0f, playerLayer);

        if (hit != null)
        {
            PlayerController player = hit.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.ApplyWind(targetVerticalSpeed, acceleration);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube((Vector2)transform.position + zoneOffset, zoneSize);
    }
}