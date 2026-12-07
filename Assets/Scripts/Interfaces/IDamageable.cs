using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Data;
using System.Collections.Generic;
using Unity.VisualScripting;

public interface IDamageable
{
    public float HP {get; set;}

    public void DealDamage(float damage);
}