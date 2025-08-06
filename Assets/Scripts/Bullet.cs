using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
   
    public delegate void bulletTriggerAction(); 
    public static event bulletTriggerAction onBulletTriggered; 
    public bool EnemyBullets = false;
    public delegate void bulletEnemyTriggerAction(); 
    public static event bulletEnemyTriggerAction onEnemyBulletTriggered;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            onBulletTriggered?.Invoke();
            Destroy(gameObject);
        }
        if (other.CompareTag("Obstacle"))
        { 
           Destroy(gameObject);
        }
        if (other.CompareTag("Player") && EnemyBullets == true)
        {
            Debug.Log("hit player");
            onEnemyBulletTriggered?.Invoke();
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject, 2 );
        }
        
    }
    private void OnCollisionEnter(Collision other)
    {
        Destroy(gameObject);
    }
}
