using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class FloateffectPickuo : MonoBehaviour
{
    Vector3 positionOffset ;
    Vector3 tempp ; 
    public float anglePerSecond = 15.0f;
    public float Height = 0.5f;
    public float freq = 1f;
    
    void Start ()
    {
        positionOffset = transform.position;
    }
    void Update()
    {
        transform.Rotate(new Vector3(0f, Time.deltaTime * anglePerSecond, 0f), Space.World);
        tempp = positionOffset;
        tempp.y += Mathf.Sin (Time.fixedTime * Mathf.PI * freq) * Height;
        transform.position = tempp;
    }
}
