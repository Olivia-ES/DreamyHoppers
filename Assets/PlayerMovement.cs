using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    [SerializeField] private Rigidbody2D rb;
    private bool isGrounded;
    private bool isFacingRight = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Horizontal movement
        horizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);
   


        Flip();
 
        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

     private void Flip()
    {
        //Debug.Log(isFacingRight);
        if (isFacingRight && horizontal <0f || !isFacingRight && horizontal > 0f)
        {
           isFacingRight = !isFacingRight;
           Vector3 localScale = transform.localScale;
           localScale.x *= -1f;
           transform.localScale = localScale;
        }
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
