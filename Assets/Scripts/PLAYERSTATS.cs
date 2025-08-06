using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PLAYERSTATS : MonoBehaviour
{
    public int MaxHp = 30;
    public int CurrentHealth{ get; private set; } = 0;
    public delegate void HeroHealthAction( int hp);
    public static event HeroHealthAction HeroHealth;
    private int dmg = 5;
    private bool healActivate = false;
    private int healing = 2;
    public GameObject EffectHealth;

   
    public HealthBarController healthbarforhero;
    // Start is called before the first frame update
    void Start()
    {
        CurrentHealth = MaxHp;
        healthbarforhero.setMaxHealth(MaxHp);
        HeroHealth?.Invoke(CurrentHealth);
    }

    private void OnEnable()
    {
        PickUp.onPickupHealthTriggered += HealActivation;
        Bullet.onEnemyBulletTriggered += DamageRecieved;
       
    }

    private void OnDisable()
    {
        PickUp.onPickupHealthTriggered -= HealActivation;
        Bullet.onEnemyBulletTriggered -= DamageRecieved;
    }
    
    void Update()
    {
        if (CurrentHealth > MaxHp)
        {
            CurrentHealth = 999;
        }
        healthbarforhero.SetHealthBar(CurrentHealth);
        HeroHealth?.Invoke(CurrentHealth);
    }
    private void FixedUpdate()
    {
        if (healActivate)
        {
            StartCoroutine(Healing());
        }
    }

    void HealActivation()
    {
        healActivate = true;
    }
    
    private IEnumerator Healing()
    {
        GameObject particles = Instantiate(EffectHealth, transform.position, Quaternion.identity);
        particles.transform.SetParent(transform);
        
            CurrentHealth++;
            yield return new WaitForSeconds(0.06f);
            healActivate = false;
            Destroy(particles);
    }

    void DamageRecieved()
    {
        CurrentHealth -= dmg;
        Debug.Log(CurrentHealth);
        healthbarforhero.SetHealthBar(CurrentHealth);
        HeroHealth?.Invoke(CurrentHealth);
    }
}
