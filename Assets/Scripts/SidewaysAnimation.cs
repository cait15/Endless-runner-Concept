using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SidewaysAnimation : MonoBehaviour
{
     private Vector3 startDirection = Vector3.left;
     private float speed = 3f;
     void Update()
     {
          transform.Translate(startDirection * speed * Time.deltaTime);

          if (transform.position.x <= -3)
          {
               startDirection = Vector3.right;
          }
          else if (transform.position.x >= 3)
          {
               startDirection = Vector3.left;
          }
     }
}
