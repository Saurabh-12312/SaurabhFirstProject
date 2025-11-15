using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private float forwardSpeed = 15f;
    
    [Header("Lane Settings")]
    [SerializeField] private int currentLane = 1; // 0: left, 1: center, 2: right
    private int maxLanes = 3;
    
    [Header("Mobile Input")]
    [SerializeField] private float mobileSwipeThreshold = 50f;
    private Vector2 touchStartPosition;
    private bool isTouching = false;
    
    private Rigidbody rb;
    private bool canMove = true;
    private float targetXPosition;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        UpdateTargetPosition();
    }
    
    private void Update()
    {
        if (!canMove) return;
        
        HandleKeyboardInput();
        HandleMobileInput();
        
        // Smooth movement to target X position
        float currentX = transform.position.x;
        float newX = Mathf.Lerp(currentX, targetXPosition, Time.deltaTime * moveSpeed);
        rb.velocity = new Vector3(newX - currentX, rb.velocity.y, forwardSpeed);
    }
    
    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.Left))
        {
            MoveLane(-1);
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.Right))
        {
            MoveLane(1);
        }
    }
    
    private void HandleMobileInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                touchStartPosition = touch.position;
                isTouching = true;
            }
            else if (touch.phase == TouchPhase.Ended && isTouching)
            {
                Vector2 touchEndPosition = touch.position;
                Vector2 swipeDelta = touchEndPosition - touchStartPosition;
                
                if (Mathf.Abs(swipeDelta.x) > mobileSwipeThreshold)
                {
                    if (swipeDelta.x < 0)
                    {
                        MoveLane(-1); // Swipe left
                    }
                    else
                    {
                        MoveLane(1); // Swipe right
                    }
                }
                isTouching = false;
            }
        }
    }
    
    private void MoveLane(int direction)
    {
        int newLane = currentLane + direction;
        
        if (newLane >= 0 && newLane < maxLanes)
        {
            currentLane = newLane;
            UpdateTargetPosition();
        }
    }
    
    private void UpdateTargetPosition()
    {
        // Calculate X position based on lane (center at 0)
        // Left lane: -laneWidth, Center: 0, Right lane: laneWidth
        targetXPosition = (currentLane - 1) * laneWidth;
    }
    
    public void DisableMovement()
    {
        canMove = false;
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    
    public int GetCurrentLane()
    {
        return currentLane;
    }
}
