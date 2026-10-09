using UnityEngine;

public class Saw : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;

    [SerializeField] float speed = 3;
    [SerializeField] float maxDistance = 5;
    [SerializeField] int direction = -1; // set to -1 to move left to right instead of right to left 
    [SerializeField] bool doesMove = true;
    Vector2 originalPos;
    void Start()
    {
        originalPos = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //if does not move will just stay still spinning on the ground to damage the player if they collide
        if (doesMove)
        {
            if (maxDistance > 0)
            {
                var newX = Mathf.PingPong(Time.fixedTime * speed, maxDistance);
                this.transform.position = originalPos + new Vector2(newX * direction, 0);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Player")
        {
            DamageHandler damageHandler = collision.collider.GetComponentInParent<DamageHandler>();
            damageHandler.TakeDamage();
        }
    }
}
