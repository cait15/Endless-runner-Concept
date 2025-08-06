using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

public class PlatformerSpawner : MonoBehaviour
{
    [Header("Level 1 stuff")]
    [SerializeField] private GameObject[] platformprefabs;
    [SerializeField] private GameObject[] railprefabs;
    [SerializeField] private GameObject BossSpawnTile;
    [SerializeField] private int intialPlatformCount = 4;
    private Vector3 spawnPosition = Vector3.zero;
    private Vector3 BossSpawnPosition = Vector3.zero;
    [Header("Level 2 stuff")]
    [SerializeField] private GameObject[] platformprefabsLevel2;
    [SerializeField] private GameObject[] railprefabsLevel2;
    [SerializeField] private GameObject BossSpawnTileLevel2;
    private Vector3 spawnPositionLevel2 = Vector3.zero; 
    private bool level2 = false;
    [SerializeField] private int level2Tracker;
    private bool bossdeath2 = true;
    public int tracker{ get; private set; } = 0;
    private bool NPA;
    private bool BossDeath = true;
    public delegate void EnemySpawnAction( int tk);
    public static event EnemySpawnAction EnemySpawnIn;
    public delegate void EnemySpawnAction2( int tk); 
    public static event EnemySpawnAction2 EnemySpawnIn2;
    
    public delegate void level1(); 
    public static event level1 level1active;
    
    public delegate void level2active(); 
    public static event level2active level2activespawn;
    
    // Start is called before the first frame update
    void Start()
    {
        SpawinIntialPlatform();
        level1active?.Invoke();

    }
    
    public void SpawinIntialPlatform()
    {
        for (int i = 0; i < intialPlatformCount; i++)
        {
            int index = Random.Range(0, 0);
            GameObject newplatformGameObject = Instantiate(platformprefabs[index], spawnPosition, Quaternion.identity);
            Platform platform = newplatformGameObject.GetComponent<Platform>();
            spawnPosition = platform.ConnectorPosition;
            level2 = false;
            NPA = true;
        }
    }
    
    private void OnEnable()
    {
        Platform.OnPlatformLeave += PlatformLeftHandler;
        LilbossguyStats.EnemyHealth += BossCheck;
        boss2health.EnemyHealth += BossCheck2;
    }

    private void OnDisable()
    {
        Platform.OnPlatformLeave -= PlatformLeftHandler;
        LilbossguyStats.EnemyHealth -= BossCheck;
        boss2health.EnemyHealth -= BossCheck2;
    

    }
    private void PlatformLeftHandler(Platform platform)
    {
        EnemySpawnIn?.Invoke(tracker);
        EnemySpawnIn2?.Invoke(level2Tracker);
        Destroy(platform.gameObject, 3);
        if (tracker == 10 )
        {
            BossDeath = false;
          
            NPA = false;
            SpawnBossPlatform();
           Debug.Log(BossDeath);
        }
        if (level2Tracker == 10 )
        {
            bossdeath2 = false;
          
            NPA = false;
            SpawnBossPlatform2();
            Debug.Log(BossDeath);
        }

        if (level2Tracker == 13)
        {
            bossdeath2 = false;
        }
        if (tracker == 15)
        {
            BossDeath = false;
          
        }
        if (level2==false && tracker == 0 && BossDeath  && NPA )
        {
            //tracker++;
            NPA = true;
           
            //Debug.Log("this should be skipped");
        }
        if ( level2==false && BossDeath && NPA)
        {
            tracker++;
            SpawnPlatform();
        }
      
        else if (level2==false && NPA == false && tracker % 10 != 0 || BossDeath  == false )
        {
            NPA = false;
            tracker++;
            SpawnRail();
        }
        else if ( level2==false && BossDeath && NPA == false )
        {
            BossDeath = true;
            NPA = true;
            level2 = true;
            tracker = 0;
            level2activespawn?.Invoke();
           
        }
        
        else if ( level2==true &&  bossdeath2 && NPA)
        {
            level2Tracker++;
            Lvl2SpawnPlatform();
        }
      
        else if (level2==true && NPA == false && level2Tracker % 10 != 0 || bossdeath2 == false )
        {
            NPA = false;
            level2Tracker++;
            SpawnRailLevel2();
        }
        
        else if ( level2==true &&  bossdeath2 && NPA == false )
        {
            BossDeath = true;
            bossdeath2 = true;
            NPA = true;
            level2 = false;
            level2Tracker = 0;
            tracker = 0;
            level1active?.Invoke();
           
        }
        
    }

    private void SpawnPlatform()
    { 
        int index = Random.Range(0, platformprefabs.Length);
       GameObject newplatformGameObject = Instantiate(platformprefabs[index], spawnPosition, Quaternion.identity);
       Platform platform = newplatformGameObject.GetComponent<Platform>();
       spawnPosition = platform.ConnectorPosition;
    }
    
    private void Lvl2SpawnPlatform()
    {
        int index = Random.Range(0, platformprefabsLevel2.Length);
        GameObject newplatformGameObject = Instantiate(platformprefabsLevel2[index], spawnPosition, Quaternion.identity);
        Platform platform = newplatformGameObject.GetComponent<Platform>();
        spawnPosition = platform.ConnectorPosition;
       
    }
    private void SpawnBossPlatform()
    {

        GameObject newplatformGameObject = Instantiate(BossSpawnTile, spawnPosition, Quaternion.identity);
        Platform platform = newplatformGameObject.GetComponent<Platform>();
        spawnPosition = platform.ConnectorPosition;
    }
    private void SpawnBossPlatform2()  
    {

        GameObject newplatformGameObject = Instantiate(BossSpawnTileLevel2, spawnPosition, Quaternion.identity);
        Platform platform = newplatformGameObject.GetComponent<Platform>();
        spawnPosition = platform.ConnectorPosition;
    }
    public void SpawnRail()
    {
        int index = Random.Range(0, railprefabs.Length);
        GameObject newplatformGameObject = Instantiate(railprefabs[index], spawnPosition, Quaternion.identity);
        Platform platform = newplatformGameObject.GetComponent<Platform>();
        spawnPosition = platform.ConnectorPosition;
    }
    
    public void SpawnRailLevel2()
    {
        int index = Random.Range(0, railprefabsLevel2.Length);
        GameObject newplatformGameObject = Instantiate(railprefabsLevel2[index], spawnPosition, Quaternion.identity);
        Platform platform = newplatformGameObject.GetComponent<Platform>();
        spawnPosition = platform.ConnectorPosition;
    }

    public void BossCheck(float hp)
    {
        if (hp > 0)
        {
            BossDeath = false ;
        }

        if (hp <= 0)
        {
            BossDeath = true;
        }
    }
    
    public void BossCheck2(float hp)
    {
        if (hp > 0)
        {
           bossdeath2 = false ;
        }
        if (hp <= 0)
        {
           bossdeath2= true;
        }
    }
}
    
    
    
    

