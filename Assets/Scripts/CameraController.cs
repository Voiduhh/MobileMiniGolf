using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform target; // The target for the camera to follow
    public float smoothSpeed = 0.125f; // Smoothing speed for camera movement
    public Vector3 offset; // Offset from the target position
    private Camera mainCamera;
    public LayerMask ballLayer;

    private PlayerInputManager playerInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = PlayerInputManager.Instance;
        mainCamera = GetComponent<Camera>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset, smoothSpeed);

        transform.LookAt(target);

        Ray ray = mainCamera.ScreenPointToRay(playerInput.PutterInput);
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Mathf.Infinity, ballLayer) && playerInput.PowerInput)
        {
            transform.RotateAround(target.position, Vector3.up, playerInput.PutterInput.x * 0.1f);
        }
    }
}
