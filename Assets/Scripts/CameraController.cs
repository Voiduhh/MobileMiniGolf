using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform target; // The target for the camera to follow
    public float smoothSpeed = 1f; // Smoothing speed for camera movement
    public float rotationSpeed = 100f; // Speed of camera rotation
    public Vector3 offset; // Offset from the target position
    public float rotationDeadzone = 0.05f; // Small buffer in the middle of the screen
    private Camera mainCamera;
    public LayerMask ballLayer;
    private PlayerInputManager playerInput;
    private BallController ballController;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = PlayerInputManager.Instance;
        mainCamera = GetComponent<Camera>();
        ballController = GetComponentInParent<BallController>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null) return;

        HandleRotation();
        HandleMovement();
    }

    void HandleRotation()
    {
        // 1. Check your Input conditions
        // Note: Make sure PutterInput is Screen coordinates for the Ray, 
        // but Stick/Delta values for the Rotation calculation.
        Ray ray = mainCamera.ScreenPointToRay(playerInput.PutterInput); // Assuming Mouse for Raycast
        RaycastHit hit;

        bool isHittingBall = Physics.Raycast(ray, out hit, Mathf.Infinity, ballLayer);

        // Combine your logic checks
        if (!isHittingBall && playerInput.PowerInput && !ballController.isDragging)
        {
            // 1. Get raw screen X position (Pixels, e.g., 0 to 1920)
            float screenX = playerInput.PutterInput.x;

            // 2. Normalize to -1 to 1 range
            // (0 = Left Edge, 0.5 = Center, 1 = Right Edge) -> (-1 Left, 0 Center, 1 Right)
            float normalizedX = (screenX / Screen.width) * 2 - 1;

            // 3. (Optional) Apply Deadzone 
            // If the value is very close to 0 (center), treat it as 0 to stop drift
            if (Mathf.Abs(normalizedX) < rotationDeadzone)
            {
                normalizedX = 0f;
            }

            // 4. Calculate rotation
            float rotateAmount = normalizedX * rotationSpeed * Time.deltaTime;

            // 5. Apply to offset
            Quaternion camTurnAngle = Quaternion.AngleAxis(rotateAmount, Vector3.up);
            offset = camTurnAngle * offset;
        }
    }
    void HandleMovement()
    {
        // 1. Calculate where the camera SHOULD be based on the Target + The (potentially rotated) Offset
        Vector3 desiredPosition = target.position + offset;

        // 2. Smoothly move there
        // Note: Added Time.deltaTime to make smoothing frame-rate independent
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed); ;

        // 3. Ensure we are always looking at the target
        transform.LookAt(target);
    }
}
