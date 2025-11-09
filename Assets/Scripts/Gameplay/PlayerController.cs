using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float clampX = 8f;
    private Rigidbody2D rb; private float move;

    private void Awake(){ rb = GetComponent<Rigidbody2D>(); }
    void Update(){ move = Input.GetAxisRaw("Horizontal"); }
    void FixedUpdate(){
        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
        var p = transform.position;
        p.x = Mathf.Clamp(p.x, -clampX, clampX);
        transform.position = p;
    }
}
