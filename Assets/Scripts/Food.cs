using System;
using UnityEngine;

public class Food : MonoBehaviour
{
    public int attackPoint = 5;

    private void OnTriggerEnter(Collider other)
    {
        var health = other.gameObject.GetComponent<HealthV1>();
        health.TakeDamage(attackPoint);
    }
}
