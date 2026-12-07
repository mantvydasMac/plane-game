using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Damageable : MonoBehaviour, IDamageable
{
    [field: SerializeField]
    public float HP {get; set;}

    public void DealDamage(float damage)
    {
        HP -= damage;
        if(HP <= 0)
        {
            Destroy(gameObject);
        }
    }
}