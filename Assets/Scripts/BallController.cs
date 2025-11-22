using System;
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
    private Camera mainCamera;

    private Vector3 dragStartPos;
    private Vector3 dragEndPos;
    private bool isDragging = false;
    private bool canShoot = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
        mainCamera = Camera.main;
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

    void ProcessInput()
    {
        if (!canShoot) return;

        //Start Drag
        if (inputManager.PowerInput)
        {
            isDragging = true;
            dragStartPos = GetMouseWorldPosition();
            lineRenderer.enabled = true;
            Console.WriteLine("Power Input: " + inputManager.PowerInput);
            Console.WriteLine("Start Pos: " + dragStartPos);
        }

        //During Drag
        if (isDragging && inputManager.PowerInput)
        {
            dragEndPos = GetMouseWorldPosition();
            //Calculate the distance between start and end positions
            Vector3 forceVec = dragStartPos - dragEndPos;

            //Clamp the line to the max power
            Vector3 clampedForceVec = Vector3.ClampMagnitude(forceVec, maxPower);

            //Draw the line (Point 0 is the ball and Point 1 is the clamped end position)
            lineRenderer.SetPosition(0, Vector3.zero);
            lineRenderer.SetPosition(1, clampedForceVec);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        //Create a ray from the camera to the mouse position
        Ray ray = mainCamera.ScreenPointToRay(inputManager.PutterInput);

        //Visualize the raycast on a horizontal plane at y=0
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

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
