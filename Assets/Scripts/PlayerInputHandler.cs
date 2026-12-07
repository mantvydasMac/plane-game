
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private PlaneControls controls;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public float YawInput {get; private set;}

    public float AccelerateInput {get; private set;}
    public float BrakeInput {get; private set;}
    public bool ShootPressed {get; private set;} = false;

    private void Awake()
    {
        controls = new PlaneControls();
    }

    private void OnEnable()
    {
        controls.Plane.Enable();

        // controls.Plane.Jump.performed += OnJump;

        controls.Plane.Shoot.started += OnShoot;
        controls.Plane.Shoot.canceled += OnShoot;
    }

    private void OnDisable()
    {
        // controls.Plane.Jump.performed -= OnJump;

        controls.Plane.Shoot.started -= OnShoot;
        controls.Plane.Shoot.canceled -= OnShoot;

        controls.Plane.Disable();
    }

    private void Update()
    {
        MoveInput = controls.Plane.Move.ReadValue<Vector2>();
        LookInput = controls.Plane.Look.ReadValue<Vector2>();
        YawInput = controls.Plane.Yaw.ReadValue<float>();
        AccelerateInput = controls.Plane.Accelerate.ReadValue<float>();
        BrakeInput = controls.Plane.Brake.ReadValue<float>();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            ShootPressed = true;
        }
        else if (context.canceled)
        {
            ShootPressed = false;
        }
    }
}
