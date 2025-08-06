using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallRunning : MonoBehaviour
{
    [Header("Wallrunning")] 
   public LayerMask whatIsWall;
   public LayerMask whatIsGround;
   public float wallJumpUpForce;
   public float wallJumpSideForce;
   public float wallRunForce;
   public float maxWallRunTime;
   private float wallRunTimer;
   [Header("Input")] 
   public KeyCode jumpKey = KeyCode.Space;
   public float horizontalInput;
   public float veriticalInput;
   [Header("Detection")]
   public float wallCheckDistance;
   public float minJumpHeight;
   private RaycastHit leftWallChecker; //Raycast is like a laser sensor that checks in 1 direction for something. These will check for walls on left or right side
   private RaycastHit rightWallChecker;
   private bool leftWall;
   private bool rightWall;
   [Header("Exiting")] 
   private bool exit;
   public float exitWallTime;
   private float exitTimer;
   [Header("References")] 
   public Transform playerCenter;
   private PlayerController pc;
   private Rigidbody body;
   public Animator am;

   
   private void Start()
   {
      body = GetComponent<Rigidbody>();
      pc = GetComponent<PlayerController>();
   }
   private void Update()
   {
      CheckingForWall();
      CheckingState();
   }

   private void FixedUpdate()
   {
      if(pc.wallrunning)
         PlayerRunningMovementOnWall();
    
   }
   private bool IsPlayerAboveGround() //Checks if Player is high enough above ground to preform wall run
   {
      return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
   }
   private void CheckingForWall()
   {                               //Start Point             direction
      rightWall = Physics.Raycast(transform.position, playerCenter.right,
         out rightWallChecker, wallCheckDistance, whatIsWall);
      //Store hit Info ^^     //Distance ^^    //Target^^ (The Mask Layer)
      
      leftWall = Physics.Raycast(transform.position, -playerCenter.right,
         out rightWallChecker, wallCheckDistance, whatIsWall);
      //there is no transform.left so we use negative right.
   }

private void InitiateWallRun()
   {
      pc.wallrunning = true;
      
      if (pc.wallrunning)
      {
         am.SetBool("WallRun", true);
      }
   }

   private void CheckingState()
   {
      float playerSpeed = pc.speed;
      float playerBaseSpeed = pc.baseSpeed;

      
      //Getting Inputs
      horizontalInput = Input.GetAxisRaw("Horizontal");
      veriticalInput = Input.GetAxisRaw("Vertical");
      
      //State 1 - Wallrunning
      if ((leftWall || rightWall)  && IsPlayerAboveGround() && !exit )
      {
         //Start Wallrun Here
         pc.speed = pc.wallRunSpeed;
         InitiateWallRun();

       
            WallJumpingAction();
            
      }
      // State 2 - Exiting
      else if (exit)
      { 
         if(pc.wallrunning)
            StopTheWallRun();
         
         pc.speed = playerSpeed;

         if (exitTimer > 0)
            exitTimer -= Time.deltaTime;

         if (exitTimer <= 0)
            exit = false;
      }
      // State 3 - None
      else
      {
         if (pc.wallrunning)
         StopTheWallRun();
         pc.speed = playerBaseSpeed;
      }
      
   }
    private void StopTheWallRun()
      { 
         am.SetBool("WallRun", false);
         Debug.Log("Stop");
         pc.wallrunning = false;
         body.useGravity = true;
      }

   private void PlayerRunningMovementOnWall()
   {
      body.useGravity = false;
      body.velocity = new Vector3(body.velocity.x,0f,body.velocity.z);
      Vector3 wallNormal = rightWall ? rightWallChecker.normal : leftWallChecker.normal; //If wall is on right use rightWallhit,normal else use leftWallhit.normal
      Vector3 wallFoward = Vector3.Cross(wallNormal, transform.up);
      //Forward Force
      body.AddForce(wallFoward * wallRunForce, ForceMode.Force);
      //Push Towards Wall
      if((!leftWall & horizontalInput > 0) && !(rightWall && horizontalInput < 0))
      body.AddForce(-wallNormal * 100, ForceMode.Force);
   }
   private void WallJumpingAction()
   {
       Vector3 wallPushingDirection = rightWall ? -transform.right : transform.right;
       //If wall is on right use right Wallhit,normal else use leftWallhit.normal
      Vector3 wallNormal = rightWall ? rightWallChecker.normal : leftWallChecker.normal;
      Vector3 ApplicationForce = (transform.up * wallJumpUpForce) + (wallNormal * wallJumpSideForce) + (wallPushingDirection * 2);
      //reset y and Add Force
      pc.body.velocity = new Vector3(pc.body.velocity.x, 0f, pc.body.velocity.z);
      exitTimer = exitWallTime;
   }
}
