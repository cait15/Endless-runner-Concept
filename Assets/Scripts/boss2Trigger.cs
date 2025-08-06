using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss2Trigger : MonoBehaviour
{
    public GameObject gameObject;
    private Ray ray;
    private void Start()
    {
        StartCoroutine(destroyPlatform());
    }
    private void Update()
    {
        Vector3 down = transform.TransformDirection(Vector3.up) * -10;
        
          if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log(hit.collider.gameObject.name);
            }

        ray = new Ray(transform.position, transform.up * -5);
        Debug.DrawRay(transform.position, down, Color.green);
    }


    IEnumerator destroyPlatform()
    {
        while (true)
        {
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject.tag == "Rail")
                {
                    Destroy(hit.transform.gameObject);
                }
            }
            yield return new WaitForSeconds(3);
        } 
      
    }
}

    
    

    
