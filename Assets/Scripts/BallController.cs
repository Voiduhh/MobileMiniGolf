using Unity.Entities;
using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(LineRenderer))]

public class BallController : MonoBehaviour
{

    private PlayerInputManager inputManager;

    [Header("Ball Settings")]
    public float maxPower = 10f;
    public float powerMultiplier = 1f;
    public float stopVel = 0.1f;

    [Header("References")]
    private Rigidbody rb;
    private LineRenderer lineRenderer;
    public Camera mainCamera;
    public LayerMask ballLayer;

    private Vector3 dragStartPos;
    private Vector3 dragEndPos;
    private bool isDragging = false;
    private bool startedDrag = false;
    private bool canShoot = true;

    [Header("Camera Settings")]
    public Transform target; // The target for the camera to follow
    public float smoothSpeed = 0.125f; // Smoothing speed for camera movement
    public Vector3 offset; // Offset from the target position

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.useWorldSpace = true;
        lineRenderer.enabled = false;

        mainCamera = GetComponentInChildren<Camera>();

        target = this.transform;
    }

    void Start()
    {
        inputManager = PlayerInputManager.Instance;
    }
    // Update is called once per frame
    void Update()
    {
        //Check if ball is stationary to allow shooting again
        if (rb.linearVelocity.magnitude < stopVel)
        {
            canShoot = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            canShoot = false;
            lineRenderer.enabled = false;
        }

        ProcessInput();
    }
    void LateUpdate()
    {
        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, target.position + offset, smoothSpeed);

        mainCamera.transform.LookAt(target);

        Ray ray = mainCamera.ScreenPointToRay(inputManager.PutterInput);
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Mathf.Infinity, ballLayer) && inputManager.PowerInput && !isDragging)
        {
            mainCamera.transform.RotateAround(target.position, Vector3.up, inputManager.PutterInput.x * 0.1f);
        }
    }

    void ProcessInput()
    {
        if (!canShoot) return;

        //Start Drag
        if (inputManager.PowerInput && !startedDrag)
        {
            Ray ray = mainCamera.ScreenPointToRay(inputManager.PutterInput);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, ballLayer))
            {
                startedDrag = true;
                isDragging = true;
                dragStartPos = GetMouseWorldPosition();
                dragEndPos = dragStartPos;

                Debug.Log("Drag Start Position: " + dragStartPos);

                //Enable the line renderer
                lineRenderer.enabled = true;
            }
        }

        //During Drag
        if (isDragging && inputManager.PowerInput)
        {
            dragEndPos = GetMouseWorldPosition();

            if (dragEndPos == Vector3.zero) dragEndPos = dragStartPos;
            //Calculate the distance between start and end positions
            Vector3 mouseVector = dragEndPos - dragStartPos;

            Debug.Log("Drag End Position: " + dragEndPos);

            //Clamp the line to the max power
            Vector3 clampedVisual = Vector3.ClampMagnitude(mouseVector, maxPower);

            //Draw the line (Point 0 is the ball and Point 1 is the clamped end position)
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position + clampedVisual);
        }

        if (!inputManager.PowerInput && isDragging)
        {
            //End Drag
            isDragging = false;
            //Disable the line renderer
            lineRenderer.enabled = false;
            //Calculate the force vector
            Vector3 forceVec = dragStartPos - dragEndPos;

            if (forceVec.magnitude < 0.1f)
            {
                startedDrag = false;
                return; // Ignore very small drags
            }
            //Clamp the force vector to the max power
            Vector3 clampedForceVec = Vector3.ClampMagnitude(forceVec * powerMultiplier, maxPower);

            //Apply the force to the ball
            rb.AddForce(clampedForceVec, ForceMode.Impulse);

            Debug.Log("Applied Force: " + (clampedForceVec * powerMultiplier));
        }

        if (!inputManager.PowerInput) startedDrag = false;
    }

    Vector3 GetMouseWorldPosition()
    {
        //Create a ray from the camera to the mouse position
        Ray ray = mainCamera.ScreenPointToRay(inputManager.PutterInput);

        //Visualize the raycast on a horizontal plane at y=0
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, transform.position.y, 0));

        //Get the point where the ray intersects the plane
        float rayDistance;

        //If it hits, return the point
        if (groundPlane.Raycast(ray, out rayDistance))
        {
            return ray.GetPoint(rayDistance);
        }
        //If it doesn't hit, return zero vector
        return Vector3.zero;
    }
}
