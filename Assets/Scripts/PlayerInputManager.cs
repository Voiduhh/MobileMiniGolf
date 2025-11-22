using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionAsset playerControls;

    [Header("Action Map Name References")]
    [SerializeField] private string actionMapName = "Player";

    [Header("Action Names")]
    [SerializeField] private string putterActionName = "Putter";
    [SerializeField] private string powerActionName = "Power";

    private InputAction putterAction;
    private InputAction powerAction;

    public Vector2 PutterInput { get; private set; }
    public bool PowerInput { get; private set; }
    public static PlayerInputManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        //Setting the actions from the action map
        putterAction = playerControls.FindActionMap(actionMapName).FindAction(putterActionName);
        powerAction = playerControls.FindActionMap(actionMapName).FindAction(powerActionName);

        RegisterInputActions();
    }

    void RegisterInputActions()
    {
        putterAction.performed += ctx => PutterInput = ctx.ReadValue<Vector2>();
        putterAction.canceled += ctx => PutterInput = Vector2.zero;

        powerAction.started += ctx => PowerInput = true;
        powerAction.canceled += ctx => PowerInput = false;
    }

    //Enable on load
    private void OnEnable()
    {
        putterAction.Enable();
        powerAction.Enable();
    }
    //Disable on unload
    private void OnDisable()
    {
        putterAction.Disable();
        powerAction.Disable();
    }

}