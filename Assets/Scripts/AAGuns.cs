using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.VisualScripting;

public class AAGuns : MonoBehaviour
{
    public Transform barrel;
    public GameObject player;

    public Transform leftGun;
    public Transform rightGun;
    public GameObject bullet;

    private System.Random random;

    public float bulletSpeed = 100f;
    public int bulletSpread = 2;

    public float shootingDistance = 200f;

    private float shootingInterval = 0.1f;

    private float time = 0f;

    void Start()
    {
        random = new System.Random();
    }

    void FixedUpdate()
    {
        Vector3 direction = (player.transform.position - barrel.transform.position).normalized;

        barrel.transform.rotation = Quaternion.LookRotation(direction);
        
        if(Vector3.Distance(player.transform.position, barrel.transform.position) <= shootingDistance)
        {
            time += Time.fixedDeltaTime;
            if(time >= shootingInterval)
            {
                // Shoot left
                GameObject bulletLeft = Instantiate(bullet);
                bulletLeft.transform.position = leftGun.position;
                bulletLeft.transform.rotation = Quaternion.Euler(
                    barrel.transform.rotation.eulerAngles.x + random.Next(-bulletSpread, bulletSpread),
                    barrel.transform.rotation.eulerAngles.y + random.Next(-bulletSpread, bulletSpread),
                    barrel.transform.rotation.eulerAngles.z + random.Next(-bulletSpread, bulletSpread)
                );
                bulletLeft.GetComponent<Rigidbody>().linearVelocity = bullet.transform.forward * bulletSpeed;

                // Shoot right
                GameObject bulletRight = Instantiate(bullet);
                bulletRight.transform.position = rightGun.position;
                bulletRight.transform.rotation = Quaternion.Euler(
                    barrel.transform.rotation.eulerAngles.x + random.Next(-bulletSpread, bulletSpread),
                    barrel.transform.rotation.eulerAngles.y + random.Next(-bulletSpread, bulletSpread),
                    barrel.transform.rotation.eulerAngles.z + random.Next(-bulletSpread, bulletSpread)
                );
                bulletRight.GetComponent<Rigidbody>().linearVelocity = bullet.transform.forward * bulletSpeed;

                time = 0;
            }
        }
    }
}