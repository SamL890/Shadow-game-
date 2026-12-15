using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public static Dictionary<string, Vector3> pos = new();

    [Header("Player Objects")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Animator playerAnim;
    public float playerHalfHeight;

    [Header("Movement Settings")]
    public float moveSpeed;
    public float jumpForce;
    public float jumpDamp; // the amount the jump is dampened when a lesser jump is performed
    public float gravityForce; // Gravity Value
    public bool canMove;
    public LayerMask interactionLayer;

    [Header("Wall Jump Settings")]
    public float wallJumpForce; // The force applied to the player when wall jumping
    public Collider2D currentWall; // Gets current wall

    [Header("Animation")]
    public string idleAnim; // Different Animation Variables 
    public string walkAnim;
    public string fallAnim;
    public string jumpAnim;
    public string wallAnim;
    public string deathAnim;

    [Header("Debug")]
    public float moveInput; // Debug info for movement
    public float moveInStatic; // Saves Move Last Move Input, used for Wall Jump
    public bool drawDebug;

    private void Start() => playerHalfHeight = spriteRenderer.bounds.extents.y; // Sets the Variable "playerHalfHeight" to half the players height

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
        if (drawDebug) // Draw Raycasts
        {
            Debug.DrawRay(transform.position, Vector2.down * (playerHalfHeight + 0.1f), Color.green); // Down Raycast
            if (moveInStatic < 0) Debug.DrawRay(transform.position, Vector2.left * (playerHalfHeight * 0.4f + 0.1f), Color.green); // Left Raycast
            else if (moveInStatic > 0) Debug.DrawRay(transform.position, Vector2.right * (playerHalfHeight * 0.4f + 0.1f), Color.green); // Right Raycast
        }

        if (!groundCheck() && !wallCheck() || (moveInput == 0 && wallCheck()) && !(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(fallAnim)))
        {
            playerAnim.Play(fallAnim);
            moveInStatic = moveInput;
        }
        else if (moveInput != 0)
        {
            moveInStatic = moveInput;
            if (!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(wallAnim)) && (wallCheck() && !groundCheck())) playerAnim.Play(wallAnim); //Animate the WallAnim Animation
            else if (!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(walkAnim)) && groundCheck()) playerAnim.Play(walkAnim); //Animate the WalkAnim Animation
        }
        else playerAnim.Play(idleAnim);
    }

    public void OnMove(InputAction.CallbackContext ctx) // Move Method
    {
        moveInput = ctx.ReadValue<Vector2>().x; // Get the current direction the player is moving, Ex: Pressing Left would return -1, while pressing right would return 1

        if (moveInput > 0) spriteRenderer.flipX = false; // Sprite Flippr 
        else if (moveInput < 0) spriteRenderer.flipX = true;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled) // If player holds down the jump button do full power jump
        {
            if (groundCheck() || (groundCheck() && wallCheck())) Jump(false); // multiple checks exist to stop an issue of Player walljumping while also on ground
            else if (!groundCheck() && wallCheck()) WallJump(false);
        }
        if (ctx.performed) // If input Canceled
        {
            if (groundCheck() || (groundCheck() && wallCheck())) Jump(true);
            else if (!groundCheck() && wallCheck()) WallJump(true);
        }
    }

    private void Jump(Boolean can)
    {
        if (!can) rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce);
        else if (can) rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce * jumpDamp);
        currentWall = null;
        StartCoroutine(moveCool(false));
    }
    private void WallJump(Boolean can)
    {
        if (!can) rb.linearVelocity = new(-(moveInStatic) * wallJumpForce, jumpForce);
        else if (can) rb.linearVelocity = new(-(moveInStatic) * wallJumpForce, jumpForce * jumpDamp);
        StartCoroutine(moveCool(true));
    }
    IEnumerator moveCool(Boolean can)
    {
        if (can == true)
        {
            canMove = false;
            yield return new WaitForSeconds(0.4f); // Wall Jump Cooldown
            canMove = true;
        }
    }

    private bool groundCheck() => Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground")); // Check if on ground
    private bool wallCheck()
    {
        if (moveInStatic < 0) return Physics2D.Raycast(transform.position, Vector2.left, playerHalfHeight * 0.4f + 0.1f, LayerMask.GetMask("Wall")); // Left Wall Check
        else if (moveInStatic > 0) return Physics2D.Raycast(transform.position, Vector2.right, playerHalfHeight * 0.4f + 0.1f, LayerMask.GetMask("Wall")); // Right Wall Check
        else return false;
    } // Check if on wall

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall")) currentWall = collision.collider;
    }

    private void FixedUpdate()
    {
        if (!wallCheck())
        {
            if ((moveInput != 0 && canMove)) rb.linearVelocityX = moveInput * moveSpeed;
            else if (canMove) rb.linearVelocityX = moveInput * moveSpeed;
        }
    }
}
