using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    // Movement variables
    public float baseForwardSpeed = 10f;
    public float laneDistance = 2.5f;
    public float jumpForce = 7f; 

    // Mobile swipe settings
    public float swipeThreshold = 50f; 

    // Component references
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider; 

    // Lane system: 0 = Left, 1 = Middle, 2 = Right
    private int currentLane = 1;

    // Movement state tracking
    private bool isGrounded = true;
    private bool isSliding = false;

    // Touch tracking vars for mobile swipes
    private Vector2 touchStartPos;
    private Vector2 touchEndPos;

    // Store original collider values to restore after sliding
    private float originalHeight;
    private float originalCenterY;

    // Power-up states
    private float speedMultiplier = 1f;
    private bool isInvincible = false;
    private bool isMagnetActive = false;
    public float magnetRadius = 10f;
    public float magnetPullSpeed = 15f;

    public void SetMagnetActive(bool state)
    {
        isMagnetActive = state;
    }

    public bool IsMagnetActive()
    {
        return isMagnetActive;
    }

    // Maze turning target rotation
    private Quaternion targetRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        originalHeight = capsuleCollider.height;
        originalCenterY = capsuleCollider.center.y;
        
        targetRotation = transform.rotation;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        HandleKeyboardInput();
        HandleTouchInput();
    }

    void HandleKeyboardInput()
    {
        if (Keyboard.current == null) return;

        // Move right
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            HandleRightInput();
        }

        // Move left
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            HandleLeftInput();
        }

        // Jump
        if (Keyboard.current.upArrowKey.wasPressedThisFrame && isGrounded)
        {
            Jump();
        }

        // Slide/Duck
        if (Keyboard.current.downArrowKey.wasPressedThisFrame && isGrounded)
        {
            StartSlide();
        }

        // Stop Slide
        if (Keyboard.current.downArrowKey.wasReleasedThisFrame)
        {
            StopSlide();
        }
    }

    void HandleTouchInput()
    {
        if (Touchscreen.current == null || Touchscreen.current.primaryTouch.press.isPressed == false)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            touchStartPos = touch.position.ReadValue();
        }

        if (touch.press.wasReleasedThisFrame)
        {
            touchEndPos = touch.position.ReadValue();
            Vector2 swipeDelta = touchEndPos - touchStartPos;

            // Horizontal Swipe
            if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
            {
                if (swipeDelta.x > swipeThreshold)
                {
                    HandleRightInput();
                }
                else if (swipeDelta.x < -swipeThreshold)
                {
                    HandleLeftInput();
                }
            }
            // Vertical Swipe
            else
            {
                if (swipeDelta.y > swipeThreshold && isGrounded)
                {
                    Jump();
                }
                else if (swipeDelta.y < -swipeThreshold && isGrounded)
                {
                    StartSlide();
                    Invoke(nameof(StopSlide), 0.7f); // Auto-reset slide
                }
            }
        }
    }

    private void HandleRightInput()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze)
        {
            // Rotate 90 degrees right
            targetRotation *= Quaternion.Euler(0, 90, 0);
        }
        else
        {
            // Shift lane right
            currentLane++;
            if (currentLane > 2) currentLane = 2;
        }
    }

    private void HandleLeftInput()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze)
        {
            // Rotate 90 degrees left
            targetRotation *= Quaternion.Euler(0, -90, 0);
        }
        else
        {
            // Shift lane left
            currentLane--;
            if (currentLane < 0) currentLane = 0;
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        float currentForwardSpeed = baseForwardSpeed * speedMultiplier;
        Vector3 forwardMove = transform.forward * currentForwardSpeed * Time.fixedDeltaTime;

        if (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze)
        {
            // Smoothly rotate the player visual to the target rotation
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 15f);

            // In maze mode, no lanes. Just move forward in the current facing direction.
            Vector3 newPosition = rb.position + forwardMove;
            rb.MovePosition(newPosition);
        }
        else
        {
            // Endless lane logic
            float targetX = 0f;
            if (currentLane == 0) targetX = -laneDistance;
            else if (currentLane == 1) targetX = 0f;
            else if (currentLane == 2) targetX = laneDistance;

            float newX = Mathf.Lerp(rb.position.x, targetX, Time.fixedDeltaTime * 10f);
            Vector3 newPosition = new Vector3(newX, rb.position.y, rb.position.z) + forwardMove;
            
            rb.MovePosition(newPosition);
        }
    }

    void Jump()
    {
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    void StartSlide()
    {
        if (isSliding) return;
        isSliding = true;

        capsuleCollider.height = originalHeight / 2f;
        capsuleCollider.center = new Vector3(capsuleCollider.center.x, originalCenterY / 2f, capsuleCollider.center.z);
    }

    void StopSlide()
    {
        capsuleCollider.height = originalHeight;
        capsuleCollider.center = new Vector3(capsuleCollider.center.x, originalCenterY, capsuleCollider.center.z);
        isSliding = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    // Power-up interfaces
    public void ApplySpeedMultiplier(float multiplier)
    {
        speedMultiplier = multiplier;
    }

    public void SetInvincible(bool state)
    {
        isInvincible = state;
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }
}