using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float horizontalPadding = 0.5f;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private Collider2D groundCollider;
    private float horizontalInput;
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
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            horizontalInput = 0f;
            return;
        }

        bool moveLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool moveRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

        if (moveLeft == moveRight)
        {
            horizontalInput = 0f;
        }
        else
        {
            horizontalInput = moveLeft ? -1f : 1f;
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
}
