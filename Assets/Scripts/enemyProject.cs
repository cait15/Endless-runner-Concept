using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyProject : MonoBehaviour
{
    public GameObject bullet;
    public float shootForce;
    public Transform attackPoint;
    private Rigidbody rb;
    public bool  timeToshot;
    private LiLBossGuyMovementStats enmAI;
    private bool dontShoot;
    public delegate void bulletEnemyTriggerAnimation(); 
    public static event bulletEnemyTriggerAnimation onEnemyBulletAnimationTrigger;
    [SerializeField] private bool Boss2 = false;
    public delegate void Boss2EnemyTriggerAnimation(); 
    public static event Boss2EnemyTriggerAnimation onBoss2EnemyAnimationTrigger;
    public delegate void Boss1EnemyTriggersound(); 
    public static event Boss1EnemyTriggersound onBoss1EnemyAnimationSound;
    public delegate void Boss2EnemyTriggersound(); 
    public static event Boss2EnemyTriggersound onBoss2EnemyAnimationSound;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        enmAI = (LiLBossGuyMovementStats)gameObject.GetComponent<LiLBossGuyMovementStats>();
    }
    
    private void OnEnable()
    {
        LilbossguyStats.EnemyDeathAnimation += stopShooting;
        boss2health.EnemyDeathAnimation += stopShooting;
    }

    private void OnDisable()
    {
        LilbossguyStats.EnemyDeathAnimation -= stopShooting;
        boss2health.EnemyDeathAnimation -= stopShooting;
    }

    private void FixedUpdate()
    {
        if (!enmAI.jumpstart && enmAI.isOnGround() && !dontShoot)
        {
            StartCoroutine(LimitHit());
            dontShoot = true;
        }
        else if  (enmAI.jumpstart && enmAI.isOnGround())
        { 
            StopCoroutine(LimitHit());
            dontShoot = false;
        }
    }
    public IEnumerator LimitHit()
    {
        while(timeToshot)
        {
            if (Boss2 == false)
            {
                onEnemyBulletAnimationTrigger?.Invoke();
            }
            else
            {
                onBoss2EnemyAnimationTrigger?.Invoke();
            }
           Invoke(nameof(Shoot),1f);
            yield return new WaitForSeconds(4f);
        }
    }
    private void Shoot()
    {
        onBoss1EnemyAnimationSound?.Invoke();
        onBoss2EnemyAnimationSound?.Invoke();
        
        //Find The exact hit postion using a raycast
        Ray ray = new Ray(rb.transform.position, transform.forward);
        RaycastHit hit;
        
        //Check if ray hits something
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(7);
        
        //calc direction from attackPoint to targetPoint
        Vector3 directionOfProj = targetPoint - attackPoint.position;
        //Instanitate bullet/projectile
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);
        //Rotate bullet to shoot direction
        currentBullet.transform.forward = directionOfProj.normalized;
        //Add Forces to bullet
        currentBullet.GetComponent<Rigidbody>().AddForce(-directionOfProj.normalized * shootForce, 
            ForceMode.Impulse);
    }

    void stopShooting()
    {
        StopAllCoroutines();
    }
}

