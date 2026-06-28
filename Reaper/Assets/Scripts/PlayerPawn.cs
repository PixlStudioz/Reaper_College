using UnityEngine;
using System.Collections;

public class PlayerPawn : MonoBehaviour

{
    public PlayerHitbox hitbox;
    private SpriteRenderer Slash;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private bool isGrounded;
    private int jumpCount;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Slash = hitbox.transform.Find("Slash").GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        anim.SetBool("IsGrounded", isGrounded);

        if (isGrounded)
        {
            jumpCount = 0;
        }
    }

    public void Move(float direction)
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        anim.SetFloat("Speed", Mathf.Abs(direction));

        // Flip sprite left/right
        if (direction > 0)
            spriteRenderer.flipX = false;
        else if (direction < 0)
            spriteRenderer.flipX = true;
    }

    public void Jump()
    {
        if (jumpCount < 2)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;
        }
    }

    public void Attack()
    {
        Debug.Log("Attack!");
        anim.SetTrigger("Attack");

        hitbox.SetActive(true);
        Slash.enabled = true;
        StartCoroutine(DisableHitbox());
    }

    IEnumerator DisableHitbox()
    {
        yield return new WaitForSeconds(0.15f);
        Slash.enabled = false;
        hitbox.SetActive(false);
    }
}