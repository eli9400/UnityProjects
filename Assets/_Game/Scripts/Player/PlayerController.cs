using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float laneWidth = 2.2f;
    [SerializeField] private float laneLerpSpeed = 14f;
    [SerializeField] private float horizontalPadding = 0.6f;

    [Header("Jump / Slide")]
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float slideDuration = 0.75f;
    [SerializeField] private float slideHeightMultiplier = 0.55f;

    [Header("Touch")]
    [SerializeField] private float swipeThreshold = 50f;

    private Rigidbody body;
    private CapsuleCollider capsule;
    private Camera mainCamera;

    private int laneIndex;
    private bool jumpRequested;
    private bool slideRequested;
    private bool isGrounded;
    private bool isSliding;
    private float slideEndTime;

    private Vector3 capsuleDefaultCenter;
    private float capsuleDefaultHeight;

    private bool touchWasPressed;
    private Vector2 touchStartPos;
    private bool touchSwipeConsumed;

    private void Awake()
    {
        // ודאות של פיזיקה תלת-ממדית לשחקן
        body = GetComponent<Rigidbody>();
        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody>();
        }

        body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // כיבוי Rigidbody2D אם נשאר מהגרסה הקודמת
        Rigidbody2D body2D = GetComponent<Rigidbody2D>();
        if (body2D != null)
        {
            body2D.simulated = false;
        }

        capsule = GetComponent<CapsuleCollider>();
        if (capsule == null)
        {
            capsule = gameObject.AddComponent<CapsuleCollider>();
            capsule.height = 1.8f;
            capsule.radius = 0.4f;
            capsule.center = new Vector3(0f, 0.9f, 0f);
        }

        capsuleDefaultCenter = capsule.center;
        capsuleDefaultHeight = capsule.height;

        if (CompareTag("Untagged"))
        {
            gameObject.tag = "Player";
        }

        EnsureVisuals();
    }

    private void Start()
    {
        mainCamera = Camera.main;
        laneIndex = 0;

        if (transform.position.y < 0.2f)
        {
            transform.position = new Vector3(transform.position.x, 1f, 0f);
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.AcceptsGameplayInput)
        {
            return;
        }

        ReadKeyboardInput();
        ReadTouchInput();
        HandleSlideTimer();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameplayRunning)
        {
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
            return;
        }

        MoveToLane();

        if (transform.position.y < -3f)
        {
            HitObstacle("Fall");
            return;
        }

        if (jumpRequested)
        {
            jumpRequested = false;
            TryJump();
        }

        if (slideRequested)
        {
            slideRequested = false;
            TrySlide();
        }
    }

    private void ReadKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        // מעבר נתיב בלחיצה
        if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            MoveLane(-1);
        }
        if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            MoveLane(1);
        }

        // קפיצה
        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpRequested = true;
        }

        // החלקה
        if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
        {
            slideRequested = true;
        }
    }

    private void ReadTouchInput()
    {
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen == null)
        {
            touchWasPressed = false;
            touchSwipeConsumed = false;
            return;
        }

        var touch = touchscreen.primaryTouch;
        bool isPressed = touch.press.isPressed;
        Vector2 currentPos = touch.position.ReadValue();

        // תזוזה לפי צד מסך בזמן נגיעה
        if (isPressed)
        {
            int desiredLane = currentPos.x < Screen.width * 0.33f ? -1 : (currentPos.x > Screen.width * 0.66f ? 1 : 0);
            laneIndex = desiredLane;
        }

        if (isPressed && !touchWasPressed)
        {
            touchStartPos = currentPos;
            touchSwipeConsumed = false;
        }

        // זיהוי swipe
        if (isPressed && !touchSwipeConsumed)
        {
            Vector2 delta = currentPos - touchStartPos;

            if (Mathf.Abs(delta.x) >= swipeThreshold && Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                MoveLane(delta.x > 0f ? 1 : -1);
                touchSwipeConsumed = true;
            }
            else if (delta.y >= swipeThreshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
            {
                jumpRequested = true;
                touchSwipeConsumed = true;
            }
            else if (-delta.y >= swipeThreshold && Mathf.Abs(delta.y) > Mathf.Abs(delta.x))
            {
                slideRequested = true;
                touchSwipeConsumed = true;
            }
        }

        if (!isPressed)
        {
            touchSwipeConsumed = false;
        }

        touchWasPressed = isPressed;
    }

    private void MoveLane(int direction)
    {
        laneIndex = Mathf.Clamp(laneIndex + direction, -1, 1);
    }

    private void MoveToLane()
    {
        float targetX = laneIndex * laneWidth;
        float currentX = body.position.x;
        float nextX = Mathf.Lerp(currentX, targetX, laneLerpSpeed * Time.fixedDeltaTime);

        // גבולות מסך לפי Camera.main
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null)
        {
            float dist = Mathf.Abs(body.position.z - mainCamera.transform.position.z);
            Vector3 left = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, dist));
            Vector3 right = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, dist));
            float minX = left.x + horizontalPadding;
            float maxX = right.x - horizontalPadding;
            nextX = Mathf.Clamp(nextX, minX, maxX);
        }

        Vector3 pos = body.position;
        pos.x = nextX;
        body.MovePosition(pos);
    }

    private void TryJump()
    {
        if (!isGrounded)
        {
            return;
        }

        Vector3 velocity = body.linearVelocity;
        velocity.y = 0f;
        body.linearVelocity = velocity;
        body.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        isGrounded = false;
        AudioManager.Instance?.PlayJump();
    }

    private void TrySlide()
    {
        if (isSliding)
        {
            return;
        }

        isSliding = true;
        slideEndTime = Time.time + slideDuration;

        capsule.height = Mathf.Max(0.6f, capsuleDefaultHeight * slideHeightMultiplier);
        float lowered = (capsuleDefaultHeight - capsule.height) * 0.5f;
        capsule.center = capsuleDefaultCenter - new Vector3(0f, lowered, 0f);
    }

    private void HandleSlideTimer()
    {
        if (!isSliding)
        {
            return;
        }

        if (Time.time < slideEndTime)
        {
            return;
        }

        isSliding = false;
        capsule.height = capsuleDefaultHeight;
        capsule.center = capsuleDefaultCenter;
    }

    private void OnCollisionEnter(Collision collision)
    {
        EvaluateGround(collision, true);

        if (collision.collider.CompareTag("Obstacle"))
        {
            HitObstacle(collision.collider.gameObject.name);
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        EvaluateGround(collision, true);
    }

    private void OnCollisionExit(Collision collision)
    {
        EvaluateGround(collision, false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Coin coin = other.GetComponent<Coin>();
            if (coin != null)
            {
                coin.Collect(this);
            }
        }

        if (other.CompareTag("Obstacle"))
        {
            HitObstacle(other.gameObject.name);
        }
    }

    private void EvaluateGround(Collision collision, bool groundedState)
    {
        if (collision == null || collision.collider == null)
        {
            return;
        }

        if (collision.collider.CompareTag("Ground") || collision.collider.gameObject.name.Contains("Ground"))
        {
            isGrounded = groundedState;
        }
    }

    private void HitObstacle(string obstacleName)
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.TriggerGameOver($"Hit {obstacleName}");
    }

    public void ForceRevive()
    {
        isGrounded = true;
        isSliding = false;
        capsule.height = capsuleDefaultHeight;
        capsule.center = capsuleDefaultCenter;

        laneIndex = 0;
        body.position = new Vector3(0f, 1f, 0f);
        body.linearVelocity = Vector3.zero;
    }

    public void ApplySkinColor(Color color)
    {
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer == null)
        {
            return;
        }

        renderer.material.color = color;
    }

    private void EnsureVisuals()
    {
        if (GetComponentInChildren<MeshFilter>() != null)
        {
            return;
        }

        // ויזואל זמני אך נקי לשחקן
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "PlayerVisual";
        visual.transform.SetParent(transform, false);
        visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        visual.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);

        Collider visualCol = visual.GetComponent<Collider>();
        if (visualCol != null)
        {
            Destroy(visualCol);
        }

        Renderer renderer = visual.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            renderer.material.color = new Color(0.2f, 0.85f, 1f);
        }

        TrailRenderer trail = gameObject.GetComponent<TrailRenderer>();
        if (trail == null)
        {
            trail = gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.22f;
            trail.startWidth = 0.18f;
            trail.endWidth = 0f;
            trail.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            trail.material.color = new Color(0.5f, 1f, 1f, 0.7f);
            trail.emitting = false;
        }
    }
}
