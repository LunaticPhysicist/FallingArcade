using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class FallingObject : MonoBehaviour
{
    [SerializeField] public float fallSpeed = 6f;
    [SerializeField] public bool isGood = false; 

    private void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);

        
        if (transform.position.y < -6f)
        {
            GameManager.I.OnDodged();
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.I.IsGameOver) return;
        if (collision.collider.CompareTag("Player"))
        {
            if (isGood)
            {
                GameManager.I.OnCaught();
                Destroy(gameObject);
            }
            else
            {
                GameManager.I.EndGame(); 
            }
        }
    }
}
