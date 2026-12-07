using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public static Dictionary<string, Vector3> pos = new();

    [Header("Player Objects")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private float moveInput;
    public LayerMask interactionLayer;

    [Header("Boolean Settings")]
    public bool isGrounded;
    private bool isTouchingWall;

    [Header("Walljump Settings")]
    private float walljumptime;
    private Collider2D lastJumpWall;
    private Collider2D currentWall;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Scene scene = SceneManager.GetActiveScene();
        if (pos.TryGetValue(scene.name, out Vector3 position))
        {
            transform.position = position;
        }
    }

    private void OnDestroy()
    {
        Scene scene = SceneManager.GetActiveScene();
        pos[scene.name] = transform.position;
    }

    private void Update()
    {
        if (walljumptime >= 0)
        {
            walljumptime -= Time.deltaTime;
        }
        if (GetComponent<Rigidbody2D>().linearVelocity.magnitude > 0.1f)
        {
            GetComponent<Animator>().SetBool("isIdle", false);
        }
        else
        {

            GetComponent<Animator>().SetBool("isIdle", true);

        }

    }

    public void OnMove(InputAction.CallbackContext ctx) // Move Method
    {
        moveInput = ctx.ReadValue<Vector2>().x; // Get the current direction the player is moving, Ex: Pressing Left would return -1, while pressing right would return 1

        if (moveInput > 0) // Flip Sprite if facing a certain direction
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        if (isGrounded) // if grounded do jump method
            Jump();
        else if (isTouchingWall) // if touching wall do wallJump method
            WallJump();
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed)
            return;

        var hit = Physics2D.OverlapBox(transform.position, transform.localScale * .5f, 0, interactionLayer);
        if (hit && hit.TryGetComponent(out Interactable I))
        {
            I.interact();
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

    private void FixedUpdate() // Movement
    {
        if (isGrounded) //if grounded disable walljump settings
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
    }
}
