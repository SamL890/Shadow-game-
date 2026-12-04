using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private Collider2D lastJumpWall;
    private Collider2D currentWall;
    private bool isTouchingWall;
    public static Dictionary<string, Vector3> pos = new();

    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Rigidbody2D rb;
    public bool isGrounded;

    public SpriteRenderer spriteRenderer;

    private float moveInput;

    private float walljumptime;

    public LayerMask interactionLayer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Scene scene = SceneManager.GetActiveScene();
        if (pos.TryGetValue(scene.name, out Vector3 position))
        {
            transform.position = position;
        }
    }

    private void Update()
    {
        if (walljumptime >= 0)
        {
            walljumptime -= Time.deltaTime;
        }
        if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.1f)
        {
            GetComponent<Animator>().SetBool("isidel", false);
        }
        else
        {

            GetComponent<Animator>().SetBool("isidel", true);

        }

    }

    private void OnDestroy()
    {
        Scene scene = SceneManager.GetActiveScene();
        pos[scene.name] = transform.position;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        
        moveInput = ctx.ReadValue<Vector2>().x;

        if (moveInput > 0)
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
       
        
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        if (isGrounded)
            Jump();
        else if (isTouchingWall)
            WallJump();
    }

    public void oninteratet(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        var hit = Physics2D.OverlapBox(transform.position, transform.localScale *.5f, 0, interactionLayer);
        if (hit && hit.TryGetComponent(out Iinteractible I))
        {
            I.interacte();
        }
    }

    private void Jump()
    {
        rb.linearVelocityY = jumpForce;
        isGrounded = false;
    }

    private void WallJump()
    {
        float x = Mathf.Sign(currentWall.transform.position.x - transform.position.x);

        rb.linearVelocity = new(-x * jumpForce, jumpForce);
        isTouchingWall = false;
        currentWall = null;

        walljumptime = 2;
    }

    private void FixedUpdate()
    {
        if (isGrounded)
        {
            isTouchingWall = false;
            currentWall = null;
            walljumptime = 0;
        }

        if (walljumptime <= 0)
        {
            rb.linearVelocityX = moveInput * moveSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            isTouchingWall = true;
            currentWall = collision.collider;
        }
        //if (isGrounded || (isTouchingWall && currentWall != lastJumpWall))
        //{
        //    isGrounded = true;
        //    Debug.Log("ggg");
        //    // rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        //    // lastJumpWall = isGrounded ? null : currentWall;

        //}

    }
}
