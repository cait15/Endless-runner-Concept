using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySPawn : MonoBehaviour
{
    public GameObject LilBossGuy;
    public GameObject LilBossGuy2;
    public enemyHealthBar enemyHealthBar;
    private void OnEnable()
    {
        PlatformerSpawner.EnemySpawnIn +=   EnemySpawnIn;
        PlatformerSpawner.EnemySpawnIn2 += EnemySpawnIn2;
    }

    private void OnDisable()
    {
        PlatformerSpawner.EnemySpawnIn -= EnemySpawnIn;
        PlatformerSpawner.EnemySpawnIn2 -= EnemySpawnIn2;

    }

    private void EnemySpawnIn(int tracker)
    {
        if (tracker  == 11)
        {
            
            StartCoroutine(LilBossGuySpawn());
           
        }
    }
    
    IEnumerator LilBossGuySpawn()
    {   
      Instantiate(LilBossGuy, transform.position, Quaternion.identity);
      Debug.Log("Spawn in homie");
        yield return null;
        }
    
    private void EnemySpawnIn2(int tracker2)
    {
        if (tracker2  == 11)
        {
            
            StartCoroutine(LilBossGuySpawn2());
           
        }
    }
    
    IEnumerator LilBossGuySpawn2()
    {   
        Instantiate(LilBossGuy2, transform.position, Quaternion.identity);
        Debug.Log("Spawn in homie 2");
        yield return null;
    }


  
}
   

