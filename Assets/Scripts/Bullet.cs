using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Bullet : MonoBehaviour
{
    public float damage = 2f;

    private float speed = 0;

    private float maxLifetime = 2f;
    private float lifetime = 0f;

    public void SetSpeed(float s)
    {
        speed = s;
    }

    void FixedUpdate()
    {
        transform.position += transform.forward * speed;

        lifetime += Time.fixedDeltaTime;
        if(lifetime > maxLifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.root.CompareTag("Facility") || other.transform.root.CompareTag("PlayerPlane"))
        {
            other.gameObject.GetComponentInParent<IDamageable>().DealDamage(damage);
        }
        Destroy(gameObject);
    }
}