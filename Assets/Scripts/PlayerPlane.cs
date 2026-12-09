using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.Collections;

public class PlayerPlane : MonoBehaviour
{
    public GameObject Camera;

    public Transform DefaultCameraParent;
    public Transform CameraParent;
    public Transform CameraPosition;
    public Transform GunPosition;
    public GameObject GunsBullet;

    public Vector3 initialVelocity;

    private Rigidbody rb;

    private float pitchSpeed = 2f;
    private float rollSpeed = 2f;
    private float yawSpeed = 0.25f;

    public float currentSpeed { get; private set; }
    private float restingSpeed = 400f;
    private float restingReturnSpeed = 0.5f;
    private float maxSpeed = 1300f;
    private float minSpeed = 50f;
    private float accelerationSpeed = 1f;
    private (float, float) stallSpeedInterval = (150f, 300f);
    private float decelerationSpeed = 1.5f;

    private float maxPitchUpSpeedDampening = 0.3f;
    private float maxPitchDownSpeedup = 0.2f;

    private float shootingInterval = 0.05f;
    private float shootingTime = 0f;

    private bool isAlive = true;
    
    public void SetIsAlive(bool a)
    {
        isAlive = a;
    }

    private float transformedSpeedDivisor = 450;

    [SerializeField] private PlayerInputHandler input;

    
    private float gravity = 1f;
    private float maxEngineThrust = 5f;

    private Vector3 velocityDirection;
    private Vector3 liftDirection;

    private Vector3 thrust;
    private Vector3 lift;
    private Vector3 weight;
    private Vector3 drag;

    void Start()
    {
        currentSpeed = restingSpeed;
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = initialVelocity;
    }

    private float LiftCoefficient(float angleOfAttack)
    {

        if(angleOfAttack >=-5 && angleOfAttack < 20)
        {
            return (0.07f*angleOfAttack) + 0.35f;
        }
        else if(angleOfAttack >= 20 && angleOfAttack < 50)
        {
            return (-0.025f*angleOfAttack) + 2.25f;
        }
        else if(angleOfAttack >= 50 && angleOfAttack < 90)
        {
            return (-0.158f * Mathf.Pow(angleOfAttack-50, 0.5f)) + 1f;
        }
        else if(angleOfAttack >= 90 && angleOfAttack <= 180)
        {
            return (-(7f/900f) * angleOfAttack) + 0.7f;
        }

        return 0f;
    }

    void FixedUpdate()
    {
        if(isAlive)
        {
            

            // SimplePhysicsUpdate();


            // Attitude control

            Vector2 pitchVector = CalculatePitchVector(transform.rotation.eulerAngles.z);
            Vector2 yawVector = CalculateYawVector(transform.rotation.eulerAngles.z);

            rb.rotation = Quaternion.Euler(
                rb.rotation.eulerAngles.x + (input.MoveInput.y * pitchVector.x * pitchSpeed) + (input.YawInput * yawVector.x * yawSpeed), 
                rb.rotation.eulerAngles.y + (input.MoveInput.y * pitchVector.y * pitchSpeed) + (input.YawInput * yawVector.y * yawSpeed), 
                rb.rotation.eulerAngles.z - input.MoveInput.x * rollSpeed
            );


            Vector3 acceleration = new Vector3();

            // Gravity
            weight = new Vector3(0, -gravity, 0);

            // Thrust
            thrust = transform.forward * maxEngineThrust * input.AccelerateInput;
            

            // Lift
            velocityDirection = rb.linearVelocity.normalized;
            liftDirection = Vector3.ProjectOnPlane(transform.up, velocityDirection);
            float angleOfAttack = Vector3.SignedAngle(transform.forward, velocityDirection, transform.right);
            
            float liftCoefficient = LiftCoefficient(angleOfAttack < -5 ? Mathf.Abs(angleOfAttack) - 10 : angleOfAttack);
            float liftForce = 0.5f * Mathf.Pow(rb.linearVelocity.magnitude, 2) * liftCoefficient * 0.00001f;
            lift = liftForce * liftDirection;

            // Drag
            float dragCoefficient = (-0.00024f * Mathf.Pow(Mathf.Abs(angleOfAttack)-90, 2)) + 2;
            float dragForce = 0.0001f * 0.5f * Mathf.Pow(rb.linearVelocity.magnitude, 2) * dragCoefficient;
            drag = dragForce * -velocityDirection;
            // Debug.Log(dragCoefficient);

            acceleration += weight + thrust + lift + drag;
            rb.linearVelocity += acceleration;

            currentSpeed = rb.linearVelocity.magnitude;

            // GUNS
        
            if(input.ShootPressed)
            {
                shootingTime += Time.fixedDeltaTime;
                if(shootingTime >= shootingInterval)
                {
                    GameObject bullet = Instantiate(GunsBullet);
                    bullet.transform.position = GunPosition.position;
                    bullet.transform.rotation = rb.rotation;
                    bullet.GetComponent<Rigidbody>().linearVelocity = bullet.transform.forward * 1.5f * currentSpeed;

                    shootingTime = 0;
                }   
            }
            
        }
    }


    void Update()
    {
        // CAMERA
        CameraParent.localRotation = Quaternion.Euler(
            DefaultCameraParent.localRotation.eulerAngles.x - (input.LookInput.y * 90f),
            DefaultCameraParent.localRotation.eulerAngles.y + (input.LookInput.x * 180f),
            DefaultCameraParent.localRotation.eulerAngles.z
        );
        Camera.transform.position = CameraPosition.position;
        Camera.transform.rotation = CameraPosition.rotation;

        
        DrawNormalizedVector(thrust, Color.blueViolet);
        DrawNormalizedVector(weight, Color.blue);
        DrawNormalizedVector(lift, Color.red);
        DrawNormalizedVector(drag, Color.green);
        DrawNormalizedVector(rb.linearVelocity, Color.yellow);
        DrawNormalizedVector(transform.forward * 10, Color.black);
        // DrawNormalizedVector(liftDirection, Color.red);
    }


    void DrawNormalizedVector(Vector3 vector, Color color)
    {
        Debug.DrawLine(rb.position, rb.position + 2f*vector, color);
    }

    private void SimplePhysicsUpdate()
    {
        // ACCELERATION
        float dampening = transform.forward.y > 0 ? 1 - (transform.forward.y * maxPitchUpSpeedDampening) : 1 + (Mathf.Abs(transform.forward.y) * maxPitchDownSpeedup);


        if(input.AccelerateInput == 0 && input.BrakeInput == 0)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, restingSpeed, restingReturnSpeed * Time.fixedDeltaTime);
        }
        else
        {
            float combinedInput = input.AccelerateInput - input.BrakeInput;
            float targetSpeed;

            if(combinedInput > 0)
            {
                targetSpeed = ((dampening*maxSpeed - restingSpeed) * combinedInput) + restingSpeed;
                currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, accelerationSpeed * combinedInput * Time.fixedDeltaTime);
            }
            else
            {
                combinedInput = Mathf.Abs(combinedInput);
                targetSpeed = ((minSpeed - restingSpeed) * combinedInput) + restingSpeed;
                float airspeedDecelerationCoefficient = currentSpeed/maxSpeed;
                currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, decelerationSpeed * combinedInput * airspeedDecelerationCoefficient * Time.fixedDeltaTime);
            }

        }


        transform.position += transform.forward * TransformSpeed(currentSpeed);

        
        // ATTITUDE CONTROL

        float controlDampening = 1f;
        // Check if stalling
        if(currentSpeed <= stallSpeedInterval.Item2)
        {
            
            controlDampening = (currentSpeed - stallSpeedInterval.Item1 > 0 ? currentSpeed - stallSpeedInterval.Item1 : 0) / (stallSpeedInterval.Item2 - stallSpeedInterval.Item1);
        }


        Vector2 pitchVector = CalculatePitchVector(transform.rotation.eulerAngles.z);
        Vector2 yawVector = CalculateYawVector(transform.rotation.eulerAngles.z);

        Vector3 newRotation = new Vector3(
            transform.rotation.eulerAngles.x + (input.MoveInput.y * pitchVector.x * pitchSpeed * controlDampening) + (input.YawInput * yawVector.x * yawSpeed * controlDampening), 
            transform.rotation.eulerAngles.y + (input.MoveInput.y * pitchVector.y * pitchSpeed  *controlDampening) + (input.YawInput * yawVector.y * yawSpeed * controlDampening), 
            transform.rotation.eulerAngles.z - input.MoveInput.x * rollSpeed * controlDampening
            );

        transform.rotation = Quaternion.Euler(newRotation);
    } 

    private float TransformSpeed(float speed)
    {
        return speed/transformedSpeedDivisor;
    }

    private Vector2 CalculatePitchVector(float rollDegrees)
    {
        Vector2 pitchVector = new Vector2(0, 0);

        if(rollDegrees < 90)
        {
            float p = rollDegrees/90;
            pitchVector = new Vector2(1-p, p);
        }
        else if(rollDegrees < 180)
        {
            float p = (rollDegrees-90)/90;
            pitchVector = new Vector2(-p, 1-p);
        }
        else if(rollDegrees < 270)
        {
            float p = (rollDegrees-180)/90;
            pitchVector = new Vector2(-(1-p), -p);
        }
        else if(rollDegrees < 360)
        {
            float p = (rollDegrees-270)/90;
            pitchVector = new Vector2(p, -(1-p));
        }

        return pitchVector;
    }

    private Vector2 CalculateYawVector(float rollDegrees)
    {
        Vector2 yawVector = new Vector2(0, 0);

        if(rollDegrees < 90)
        {
            float p = rollDegrees/90;
            yawVector = new Vector2(-p, 1-p);
        }
        else if(rollDegrees < 180)
        {
            float p = (rollDegrees-90)/90;
            yawVector = new Vector2(-(1-p), -p);
        }
        else if(rollDegrees < 270)
        {
            float p = (rollDegrees-180)/90;
            yawVector = new Vector2(p, -(1-p));
        }
        else if(rollDegrees < 360)
        {
            float p = (rollDegrees-270)/90;
            yawVector = new Vector2(1-p, p);
        }

        return yawVector;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Terrain") || other.CompareTag("Facility"))
        {
            isAlive = false;
        }
    }
}