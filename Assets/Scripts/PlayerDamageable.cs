using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.VisualScripting;

public class PlayerDamageable : MonoBehaviour, IDamageable
{
    [field: SerializeField]
    public float HP {get; set;}

    private PlayerPlane playerPlane;

    void Start()
    {
        playerPlane = gameObject.GetComponent<PlayerPlane>();
    }

    public void DealDamage(float damage)
    {
        HP -= damage;
        if(HP <= 0)
        {
           playerPlane.SetIsAlive(false);
        }
    }
}