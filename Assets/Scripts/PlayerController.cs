using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    public float baseSpeed = 7;
    public float speed = 7;
    [SerializeField] public float wallRunSpeed = 15;
    public Rigidbody body;
    [SerializeField] private float jumpHeight = 3;
    [SerializeField] private float jumpHeightBoost = 2  ;
    public Transform orientation;
    [SerializeField] private float jumpPeakTime = 0.5f;
    [SerializeField] private float jumpLandTime = 0.35f;
    [SerializeField] private Transform groundCheckOrigin;
    [SerializeField] private Vector3 groundCheckBoxSize = new Vector3(0.8f, 0.05f, 0.8f);
    [SerializeField] private LayerMask groundMask;
    public bool wallrunning;
    private bool jumpPressed;
    public bool playerALive = true;
    private bool isJumpBoostActive;
    public Animator animatorController;
    private Vector3 JumpBoost;
    public GameObject EffectSpeed;
    public GameObject EffectJump;
    private bool isSpeedBoostActive;
    public delegate void PlayerWalkingAction();
    public static event PlayerWalkingAction OnPlayerWalking;
    public delegate void PlayerJumpAction();
    public static event PlayerJumpAction OnPlayerJump;
    public delegate void PlayerDeathAction();
    public static event PlayerDeathAction OnDeath;
    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }
    void Update()
    {
        moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
      
            if (Input.GetKeyDown(KeyCode.Space))
            {
                animatorController.SetBool("Jump", true);
                OnPlayerJump?.Invoke();
                OnPlayerWalking?.Invoke();
                jumpPressed = true;
                Invoke(nameof(AnimationCancle), 1.2f);
            }
            if (transform.position.y < -7)
            {
                killPlayer();
            }
    }
    private void FixedUpdate()
    {
        if (!playerALive) return;
        float verticalSpeed = body.velocity.y;
        Vector3 verticalVelocity = Vector3.zero;
        if (jumpPressed && isOnGround())
        {
            verticalVelocity = CalculateJumpVelocity() * Vector3.up;
        }
        if ( isOnGround()&& isSpeedBoostActive == true)
        {
            StartCoroutine(speedPickup());
            if (isJumpBoostActive)
            {
                StopCoroutine(JumpPickup());
            }
        }
        if ( isOnGround()&& isJumpBoostActive == true && jumpPressed)
        {
         
            StartCoroutine(JumpPickup());
           verticalVelocity = JumpBoost;
           if (isSpeedBoostActive)
           {
               StopCoroutine(speedPickup());
           }
        }
        else
        {
            verticalVelocity += Vector3.up * (verticalSpeed - CalculateGravity() * Time.deltaTime);
        }
        jumpPressed = false;
        body.velocity = new Vector3(moveInput.x, 0, 0).normalized * speed;
        transform.position += transform.forward * speed *  Time.deltaTime;
        body.velocity += verticalVelocity;
    }
    public float CalculateJumpVelocity()
    {
        return (2 * jumpHeight) / jumpPeakTime;
    }

    private void AnimationCancle()
    {
        animatorController.SetBool("Jump", false);
    }
  private float CalculateGravity()
    {
        float time = body.velocity.y > 0 ? jumpPeakTime : jumpLandTime;
        return (2 * jumpHeight) / (time * time);
    }
    private float CalculateJumpBoost()
    {
        return (2 * jumpHeightBoost) / jumpPeakTime;// jumpboost effect
    }
    private bool isOnGround()
    {
        Collider[] colliders = Physics.OverlapBox(
            groundCheckOrigin.position,
            groundCheckBoxSize * 0.5f,
            Quaternion.identity,
            groundMask);
        return colliders.Length > 0;
    }
    private void OnEnable()
    {
        PickUp.onPickupJumpTriggered += OnPickupJumpTriggered;
        PLAYERSTATS.HeroHealth += HealthCheck;
        PickUp.onPickupSpeedTriggered += onSpeedPickupTriggered;
       
    }

    private void OnDisable()
    { PickUp.onPickupSpeedTriggered -= onSpeedPickupTriggered;
      PickUp.onPickupJumpTriggered -= OnPickupJumpTriggered; // listens for the pickup being triggered
      PLAYERSTATS.HeroHealth -= HealthCheck;
    }
    private IEnumerator speedPickup()
    {    GameObject particles = Instantiate(EffectSpeed, transform.position, Quaternion.identity);
        particles.transform.SetParent(transform);
        float speedBoost = speed * 1.5f;
        speed = speedBoost;
        yield return new WaitForSeconds(2);
        isSpeedBoostActive = false;
        Destroy(particles);
    }
    private IEnumerator JumpPickup()
    {
        GameObject particles = Instantiate(EffectJump, transform.position, Quaternion.identity);
        particles.transform.SetParent(transform);
      JumpBoost = CalculateJumpBoost() * Vector3.up;
        yield return new WaitForSeconds(2);
        isJumpBoostActive = false;
        Destroy(particles);
    }
    private void OnPickupJumpTriggered()
    {
        isJumpBoostActive = true;
    }

    private void onSpeedPickupTriggered()
    {
        isSpeedBoostActive = true;
    }
    public void killPlayer()
    {
        OnDeath?.Invoke();
        Vector3 currentVel = new Vector3(body.velocity.x, body.velocity.y, body.velocity.z);
        if ( currentVel == Vector3.zero)
        playerALive = false;
        GameManger.Instance.GameOver();
    }
    public void HealthCheck(int hp)
    {
        if (hp <= 0)
        {
            killPlayer();
        }
    }
    
}
