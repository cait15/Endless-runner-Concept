using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiLBossGuyMovementStats : MonoBehaviour
{
    private Vector2 moveInput;
    public float[] xDirectionBoss;
    private int ArrayPosition = 0;
    public float speed = 7;
    private float jumpHeight = 2;
    private float jumpPeakTime = 0.4f;
    private float jumpLandTime = 1.75f;
    public bool jumpstart { get; private set; }= false;
    private bool jumpPressed;
    [SerializeField] private Transform groundCheckOrigin;
    [SerializeField] private Vector3 groundCheckBoxSize = new Vector3(0.8f, 0.05f, 0.8f);
    [SerializeField] private LayerMask groundMask;
    public float jumpForce=2.5f;
    float velocity;
    public Rigidbody body;
    public delegate void JumpUpdateAction();
    public static event JumpUpdateAction OnJumpUpdateAction;
    void Start()
    {
        StartCoroutine(BossAI());
       
    }
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }
    private void OnEnable()
    {
        LilbossguyStats.EnemyDeathAnimation += bossMovement;
        boss2health.EnemyDeathAnimation += bossMovement;
    }
    private void OnDisable()
    {
        LilbossguyStats.EnemyDeathAnimation -= bossMovement;
        boss2health.EnemyDeathAnimation-= bossMovement;
    }
    private void FixedUpdate()
    {
        Vector3 verticalVelocity = Vector3.zero; // stationery 
        float verticalSpeed = body.velocity.y;
        if (jumpstart && isOnGround())
        {
           velocity = jumpForce;
        }
        else 
        {
           velocity += verticalSpeed - CalculateGravity() * Time.deltaTime; //gravity * Time.deltaTime;
        }
         if (isOnGround() && velocity < 0)
        {
            velocity = 0;
        }
        jumpstart = false;
        transform.position += transform.forward * speed *  Time.deltaTime;
        transform.Translate(new Vector3(0, velocity, 0) * Time.deltaTime);

    }
    private float CalculateGravity()
    {
        float time = body.velocity.y > 0 ? jumpPeakTime : jumpLandTime;
        return (2 * jumpHeight) / (time * time);
    }
    public bool isOnGround()
    {
        Collider[] colliders = Physics.OverlapBox(
            groundCheckOrigin.position,
            groundCheckBoxSize * 0.5f,
            Quaternion.identity,
            groundMask);
        return colliders.Length > 0;
    }
    IEnumerator BossAI()
    {
        while (true)
        {  
            body.velocity =new Vector3(xDirectionBoss[ArrayPosition], 0, 0);
            jumpstart = true;
            ArrayPosition += 1;
            
            if (ArrayPosition > 13)
            {
                ArrayPosition = 4;
            }
            yield return new WaitForSeconds(10);
        }
    }
    void bossMovement()
    {
       StopAllCoroutines();
    }
}
