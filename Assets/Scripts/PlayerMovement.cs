using UnityEngine;

[SelectionBase]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float acceleration = 50f;
    [SerializeField] float deceleration = 60f;

    public int facingDirection = 1;

    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator anim;

    Vector2 input;

    public void SetInput(Vector2 input)
    {
        this.input = input.normalized;

        if ((input.x > 0 && transform.localScale.x < 0) ||
            (input.x < 0 && transform.localScale.x > 0))
        {
            Flip();
        }

        anim.SetFloat("horizontal", Mathf.Abs(input.x));
        anim.SetFloat("vertical", Mathf.Abs(input.y));
    }

    void FixedUpdate()
    {
        Vector2 targetVelocity = input * maxSpeed;

        float accel = input.sqrMagnitude > 0 ? acceleration : deceleration;

        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            accel * Time.fixedDeltaTime
        );
    }

    void Flip()
    {
        facingDirection *= -1;

        transform.localScale = new Vector3(
            transform.localScale.x * -1,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        rb.gravityScale = 0f;
    }
}