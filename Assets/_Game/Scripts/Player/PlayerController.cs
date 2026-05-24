using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float jumpForce = 7f;
    [SerializeField]
    private float horizontalPadding = 0.5f;
    [SerializeField]
    private float swipeThreshold = 50f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Collider2D groundCollider;
    private float horizontalInput;
    private bool jumpRequested;
    private bool isGrounded;
    private bool touchWasPressed;
    private bool touchSwipeConsumed;
    private Vector2 touchStartPosition;
    private Camera mainCamera;

    // שמירת הפניה לרכיב הפיזיקה
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        mainCamera = Camera.main;

        // חיפוש קרקע בשם Ground לצורך הגבלה בטוחה של תנועה
        GameObject groundObject = GameObject.Find("Ground");
        if (groundObject != null)
        {
            groundCollider = groundObject.GetComponent<Collider2D>();
        }
    }

    // קריאת מקשים מה-Input System החדש
    private void Update()
    {
        float keyboardInput = 0f;
        float touchInput = 0f;
        bool keyboardJumpPressed = false;
        bool touchJumpPressed = false;

        // קלט מחשב: תנועה וקפיצה
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            bool moveLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            bool moveRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

            if (moveLeft != moveRight)
            {
                keyboardInput = moveLeft ? -1f : 1f;
            }

            keyboardJumpPressed = keyboard.spaceKey.wasPressedThisFrame ||
                                  keyboard.wKey.wasPressedThisFrame ||
                                  keyboard.upArrowKey.wasPressedThisFrame;
        }

        // קלט מובייל: צד שמאל/ימין + swipe למעלה
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null)
        {
            var touch = touchscreen.primaryTouch;
            bool isPressed = touch.press.isPressed;
            Vector2 position = touch.position.ReadValue();

            if (isPressed)
            {
                touchInput = position.x < (Screen.width * 0.5f) ? -1f : 1f;
            }

            // תחילת נגיעה
            if (isPressed && !touchWasPressed)
            {
                touchStartPosition = position;
                touchSwipeConsumed = false;
            }

            // זיהוי Swipe למעלה לקפיצה
            if (isPressed && !touchSwipeConsumed)
            {
                Vector2 swipeDelta = position - touchStartPosition;
                bool isSwipeUp = swipeDelta.y >= swipeThreshold &&
                                 Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x);

                if (isSwipeUp)
                {
                    touchJumpPressed = true;
                    touchSwipeConsumed = true;
                }
            }

            // סוף נגיעה
            if (!isPressed)
            {
                touchSwipeConsumed = false;
            }

            touchWasPressed = isPressed;
        }
        else
        {
            touchWasPressed = false;
            touchSwipeConsumed = false;
        }

        // עדיפות לקלט מחשב, אחרת קלט מגע
        horizontalInput = keyboardInput != 0f ? keyboardInput : touchInput;

        // שומרים בקשת קפיצה עד FixedUpdate
        bool jumpPressed = keyboardJumpPressed || touchJumpPressed;
        if (jumpPressed)
        {
            jumpRequested = true;
        }
    }

    // תנועה אופקית דרך Rigidbody2D בלבד
    private void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        // מהירות אופקית לפי קלט
        Vector2 velocity = rb.linearVelocity;
        velocity.x = horizontalInput * moveSpeed;
        rb.linearVelocity = velocity;

        // קפיצה רק כאשר השחקן על הקרקע
        if (jumpRequested && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
        jumpRequested = false;

        // חישוב גבולות מסך לפי Camera.main
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        float distanceFromCamera = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
        Vector3 leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, distanceFromCamera));
        Vector3 rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, distanceFromCamera));

        float minX = leftEdge.x + horizontalPadding;
        float maxX = rightEdge.x - horizontalPadding;

        // בנוסף: לא לצאת מגבולות הקרקע
        if (groundCollider != null)
        {
            float playerHalfWidth = 0.5f;
            if (playerCollider != null)
            {
                playerHalfWidth = playerCollider.bounds.extents.x;
            }

            float groundMinX = groundCollider.bounds.min.x + playerHalfWidth;
            float groundMaxX = groundCollider.bounds.max.x - playerHalfWidth;

            minX = Mathf.Max(minX, groundMinX);
            maxX = Mathf.Min(maxX, groundMaxX);
        }

        if (minX > maxX)
        {
            float centerX = (minX + maxX) * 0.5f;
            minX = centerX;
            maxX = centerX;
        }

        // הגבלת X סופית
        Vector2 clampedPosition = rb.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);
        rb.position = clampedPosition;
    }

    // בדיקת מגע קרקע בעזרת Collision2D מול Ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsGroundCollision(collision))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsGroundCollision(collision))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGroundCollision(collision))
        {
            isGrounded = false;
        }
    }

    // תמיכה ב-Tag "Ground" או בשם/Collider של Ground
    private bool IsGroundCollision(Collision2D collision)
    {
        if (collision == null)
        {
            return false;
        }

        if (groundCollider != null && collision.collider == groundCollider)
        {
            return true;
        }

        if (collision.gameObject.name == "Ground")
        {
            return true;
        }

        return collision.gameObject.tag == "Ground";
    }
}
