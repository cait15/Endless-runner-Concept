using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Platform : MonoBehaviour
{
    [SerializeField]private Transform connector;
    [SerializeField] private Transform EnemySpawn;
     public delegate void PlatformLeaveActon(Platform platform);
     public static event PlatformLeaveActon OnPlatformLeave;
     RaycastHit hitTarget;
     public LayerMask obstacle;
     private PlayerController playerController;
    public Vector3 ConnectorPosition => connector.position;
    public Vector3 BossConnectorPosition => EnemySpawn.position;
    // Start is called before the first frame update
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;
        OnPlatformLeave?.Invoke(this);
    }
    private void OnCollisionEnter(Collision impact)
    {
        bool targetHit = Physics.Raycast(playerController.transform.position, playerController.orientation.forward, out hitTarget, 0.7f,
            obstacle);
        Vector3 playerNorm = new Vector3(playerController.body.velocity.x, playerController.body.velocity.y,
            playerController.body.velocity.z).normalized;
        float hitOrMiss = Vector3.Dot(playerNorm, hitTarget.normal);
        if (targetHit == false && hitOrMiss >= -0.95f)
        {
            playerController.killPlayer();
        }
    }
    
}
