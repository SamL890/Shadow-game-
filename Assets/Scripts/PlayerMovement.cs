using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class PlayerMovement : MonoBehaviour
{
    public static Dictionary<string, Vector3> pos = new();

    [Header("Player Objects")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    public Animator playerAnim;
    public float rbGrav;
    public float rbLindamp;
    public float playerHalfHeight;

    [Header("Movement Settings")]
    public float moveSpeed;
    public float jumpForce;
    public float wallJumpForce; // The force applied to the player when wall jumping
    public float jumpDamp; // the amount the jump is dampened when a lesser jump is performed
    public float gravityForce; // Gravity Value
    public bool canMove;
    public LayerMask interactionLayer;
    public bool canBuffer;

    [Header("Animation")]
    public string idleAnim; // Different Animation Variables 
    public string walkAnim;
    public string fallAnim;
    public string jumpAnim;
    public string wallAnim;
    public string deathAnim;

    [Header("Sounds")]
    public AudioSource audSrc;
    public AudioClip randSnd;
    public AudioClip[] stepSounds;
    public AudioClip[] jumpnfallSounds;
    public enum soundType {step, jumpnfall, die, cling};

    [Header("Debug")]
    public float moveInput; // Debug info for movement
    public float moveInStatic; // Saves Move Last Move Input, used for Wall Jump
    public float moveY; // Y Movement Velocity
    public bool debugMode; // Debug Mod Activation
    public bool disSound;


    // Methods Start Here :
    //---------------------



    private void Start() => playerHalfHeight = spriteRenderer.bounds.extents.y; // Sets the Variable "playerHalfHeight" to half the players height
    void Awake()
    {
        rbLindamp = rb.linearDamping;
        rbGrav = rb.gravityScale;
        spriteRenderer = GetComponent<SpriteRenderer>();

        Scene scene = SceneManager.GetActiveScene();
        if (pos.TryGetValue(scene.name, out Vector3 position)) transform.position = position;
    }
    private void OnDestroy()
    {
        Scene scene = SceneManager.GetActiveScene();
        pos[scene.name] = transform.position;
    }
    
    // Update Method
    private void Update()
    {
        // Debug Raycasts
        if (debugMode)
        {
            moveY = rb.linearVelocityY; // Sets Y Debug value to the current Vertical Linear Vel
            Debug.DrawRay(transform.position, Vector2.down * (playerHalfHeight + 0.1f), Color.green); // Down Raycast
            if (moveInStatic < 0) Debug.DrawRay(transform.position, Vector2.left * (playerHalfHeight * 0.4f + 0.1f), Color.green); // Left Raycast
            else if (moveInStatic > 0) Debug.DrawRay(transform.position, Vector2.right * (playerHalfHeight * 0.4f + 0.1f), Color.green); // Right Raycast
        }

        // Animation Checks
        if (!groundCheck() && !wallCheck())
        {
            if (moveInput != 0) moveInStatic = moveInput;
            rb.gravityScale = rbGrav;
            rb.linearDamping = rbLindamp;
            if ((!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(jumpAnim)) && rb.linearVelocityY > 0) || (moveInput == 0 && wallCheck())) playerAnim.Play(jumpAnim);
            else if ((!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(fallAnim)) && rb.linearVelocityY < 0) || (moveInput == 0 && wallCheck())) playerAnim.Play(fallAnim);
        }
        else if (moveInput != 0) // If moving do:
        {
            moveInStatic = moveInput;
            if ((wallCheck() && !groundCheck())) //Animate the WallAnim Animation (Wall Cling)
            {
                rb.gravityScale = 1; // Changes the gravity of the player to make the player gain friction on the wall
                rb.linearDamping = 3.5f;
                playerAnim.Play(wallAnim);
            }
            else if (!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(walkAnim)) && groundCheck()) //Animate the WalkAnim Animation
            {
                rb.gravityScale = rbGrav;
                rb.linearDamping = rbLindamp;
                playerAnim.Play(walkAnim);
            }
        }
        else if (moveInput == 0) // If not moving do:
        {
            rb.gravityScale = rbGrav;
            rb.linearDamping = rbLindamp;
            if (wallCheck() && !groundCheck() && canBuffer)
            {
                canBuffer = false;
                StartCoroutine(moveCool(false));
            }
            else if ((!wallCheck() && groundCheck()) || (wallCheck() && groundCheck())) // If on ground and not moving do:
            {
                playerAnim.Play(idleAnim);
                canBuffer = true; 
            }
        }

    }
    
    // On Movement Method
    public void OnMove(InputAction.CallbackContext ctx) // Move Caller Method 
    {
        moveInput = ctx.ReadValue<Vector2>().x; // Get the current direction the player is moving, Ex: Pressing Left would return -1, while pressing right would return 1

        if (moveInput > 0) spriteRenderer.flipX = false; // Sprite Flippr 
        else if (moveInput < 0) spriteRenderer.flipX = true;
    }
    public void OnJump(InputAction.CallbackContext ctx) // Jump Caller Method 
    {
        canBuffer = true;
        if (ctx.canceled) // If player holds down the jump button do full power jump
        {
            if (groundCheck() || (groundCheck() && wallCheck())) Jump(false); // multiple checks exist to stop an issue of Player walljumping while also on ground
            else if ((!groundCheck() && wallCheck())) WallJump(false);
        }
        if (ctx.performed) // If input Canceled
        {
            if (groundCheck() || (groundCheck() && wallCheck())) Jump(true);
            else if ((!groundCheck() && wallCheck())) WallJump(true);
        }
    } 

    // Jump Methods
    private void Jump(Boolean can)
    {
        if (!can) rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce);
        else if (can) rb.linearVelocity = new Vector2(rb.linearVelocityY, jumpForce * jumpDamp);
    }
    private void WallJump(Boolean can)
    {
        if (!can) rb.linearVelocity = new(-(moveInStatic) * wallJumpForce, jumpForce);
        else if (can) rb.linearVelocity = new(-(moveInStatic) * wallJumpForce, jumpForce * jumpDamp);
        StartCoroutine(moveCool(true));
    }

    // Check Methods
    private bool groundCheck() => Physics2D.Raycast(transform.position, Vector2.down, playerHalfHeight + 0.1f, LayerMask.GetMask("Ground")); // Check if on ground
    private bool wallCheck() // Check if on wall 
    {
        if (moveInStatic < 0) return Physics2D.Raycast(transform.position, Vector2.left, playerHalfHeight * 0.4f + 0.1f, LayerMask.GetMask("Ground")); // Left Wall Check
        else if (moveInStatic > 0) return Physics2D.Raycast(transform.position, Vector2.right, playerHalfHeight * 0.4f + 0.1f, LayerMask.GetMask("Ground")); // Right Wall Check
        else return false;
    }

    // Movement Cooldown
    IEnumerator moveCool(bool var)
    {
        if (var == true)
        {
            canMove = false;
            yield return new WaitForSeconds(0.4f); // Wall Jump Cooldown
            canMove = true;
        }
        else if (var == false)
        {
            if (!(playerAnim.GetCurrentAnimatorStateInfo(0).IsName(wallAnim))) playerAnim.Play(wallAnim);
            yield return new WaitForSeconds(1);
            canBuffer = true;
        }
    }

    // Sound Method
    public void FootstepSound(soundType type)
    {
        if (!disSound)
        {
            if (type == soundType.step) randSnd = stepSounds[Random.Range(0, stepSounds.Length)];
            else if (type == soundType.jumpnfall) randSnd = jumpnfallSounds[Random.Range(0, jumpnfallSounds.Length)];
            audSrc.clip = randSnd;
            audSrc.Play();
        }
    }

    // Player Moving Method
    private void FixedUpdate() 
    {
        if (!wallCheck())
        {
            if ((moveInput != 0 && canMove)) rb.linearVelocityX = moveInput * moveSpeed; // Moves the player Object
            else if (canMove) rb.linearVelocityX = moveInput * moveSpeed; // Ditto
        }
    }
}
