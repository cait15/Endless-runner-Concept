using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss2health : MonoBehaviour
{
    // Start is called before the first frame update
    public float Health { get; private set; } = 0;
    public enemyHealthBar enemyHealthBar;
    private int dmg = 10;
    public delegate void EnemyHealthAction(float hp);
    public static event EnemyHealthAction EnemyHealth;
    public delegate void EnemyDeathAction();
    public static event EnemyDeathAction EnemyDeath;
    public delegate void EnemyDeathActionAnimation();
    public static event EnemyDeathActionAnimation EnemyDeathAnimation;
    void Start()
    {
        Health = 50;
        enemyHealthBar.setMaxHealth(Health);
    }
    private void OnEnable()
    {
        Bullet.onBulletTriggered += damageReceived;
    }
    private void OnDisable()
    {
        Bullet.onBulletTriggered -= damageReceived;
    }
    void damageReceived()
    {
        Health -= dmg;
        enemyHealthBar.SetHealthBar(Health);
        Debug.Log(Health);
    }
    void Update()
    {
        EnemyHealth?.Invoke(Health);
        if (Health <= 0)

        {
            Health = -10;
            EnemyHealth?.Invoke(Health);
            EnemyDeathAnimation?.Invoke();
         
            StartCoroutine(DeathInvocation());
          
        }
    }
    IEnumerator DeathInvocation()
    {
        yield return new WaitForSeconds(3f);
        EnemyDeath?.Invoke();
        Destroy(this.gameObject);
        
    }
}
