using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShootingTest : MonoBehaviour
{
    public GameObject bullet;
    public float shootForce;
    public Transform attackPoint;
    private Rigidbody rb;
    int bulletsLeft, bulletsShot;
    public int magazineSize = 4;
    public int magazineSize2 = 4;
    public GameObject[] ammo;
    private bool dontShoot;
    public delegate void PlayerShootSound(); 
    public static event PlayerShootSound PlayerShootSoundTrigger;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        bulletsLeft = magazineSize;
    }
    private void Update()
    {
        if (Input.GetButtonDown("Fire1") && bulletsLeft > 0)
        {
             Shoot();
             magazineSize2 -= 1;
             ammo[magazineSize2].gameObject.SetActive(false);
        }

        if (bulletsShot >= 4 && Input.GetKeyDown(KeyCode.R))
        {
            Invoke(nameof(Reload), 2);
        }
    }
    private void Reload()
    {
        bulletsShot = 0;
        bulletsLeft = magazineSize;
        magazineSize2 = 4;
        for (int i = 0; i <= 3; i++)
        {
            ammo[i].gameObject.SetActive(true);
        }
    }
    private void Shoot()
    {
        PlayerShootSoundTrigger?.Invoke();
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);
        currentBullet.GetComponent<Rigidbody>().AddForce(attackPoint.forward * shootForce, ForceMode.Impulse);
        bulletsLeft--;
        bulletsShot++;
    }
    
}
