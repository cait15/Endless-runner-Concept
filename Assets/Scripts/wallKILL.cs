using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class wallKILL : MonoBehaviour
{
    private PlayerController playerController;
    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;
        playerController.killPlayer();
    }
    
}
