using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public delegate void PickUpJumpTriggerAction(); // delegate = list of methods, stores list of methods that needs to be excuted upon getting triggered

    public static event PickUpJumpTriggerAction onPickupJumpTriggered; //  the trigger event calls all the methods in the delegate and excutes it

    public delegate void PickUpSpeedTriggerAction(); // delegate = list of methods, stores list of methods that needs to be excuted upon getting triggered

    public static event PickUpSpeedTriggerAction onPickupSpeedTriggered; //  the trigger event calls all the methods in the delegate and excutes it

    public delegate void PickUpHealthTriggerAction(); // delegate = list of methods, stores list of methods that needs to be excuted upon getting triggered

    public static event PickUpHealthTriggerAction onPickupHealthTriggered;
    
    public bool isJumpPickup;
    public bool isSpeedPickup;
    public bool isHealthPickup;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (onPickupJumpTriggered != null && isJumpPickup)
        {
            onPickupJumpTriggered?.Invoke();
         
        }
         if (onPickupSpeedTriggered!= null && isSpeedPickup)
        {
            onPickupSpeedTriggered?.Invoke();
           
        }
        else if (onPickupHealthTriggered != null && isHealthPickup)
        {
            onPickupHealthTriggered?.Invoke();
            
        }
     

        Destroy(gameObject);
    }
}
