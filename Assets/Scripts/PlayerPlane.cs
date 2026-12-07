using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;

public class PlayerPlane : MonoBehaviour
{
    public GameObject Camera;

    public Transform DefaultCameraParent;
    public Transform CameraParent;
    public Transform CameraPosition;
    public Transform GunPosition;
    public GameObject GunsBullet;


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

    void Start()
    {
        currentSpeed = restingSpeed;
    }

    void FixedUpdate()
    {
        if(isAlive)
        {
            // CAMERA
            CameraParent.localRotation = Quaternion.Euler(
                DefaultCameraParent.localRotation.eulerAngles.x - (input.LookInput.y * 90f),
                DefaultCameraParent.localRotation.eulerAngles.y + (input.LookInput.x * 180f),
                DefaultCameraParent.localRotation.eulerAngles.z
            );
            Camera.transform.position = CameraPosition.position;
            Camera.transform.rotation = CameraPosition.rotation;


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

            // GUNS
            
            if(input.ShootPressed)
            {
                shootingTime += Time.fixedDeltaTime;
                if(shootingTime >= shootingInterval)
                {
                    GameObject bullet = Instantiate(GunsBullet);
                    bullet.transform.position = GunPosition.position;
                    bullet.transform.rotation = transform.rotation;
                    bullet.GetComponent<Bullet>().SetSpeed(2.5f * TransformSpeed(currentSpeed));

                    shootingTime = 0;
                }   
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Terrain") || other.CompareTag("Facility"))
        {
            isAlive = false;
        }
    }
}