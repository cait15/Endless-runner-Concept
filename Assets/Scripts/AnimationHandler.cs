using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    public Animator animatorController;
    private void OnEnable()
    {
        LiLBossGuyMovementStats.OnJumpUpdateAction += JumpingAnimation;
        enemyProject.onEnemyBulletAnimationTrigger += attackAnimation;
        LilbossguyStats.EnemyDeathAnimation += deathAnimation;
        enemyProject.onBoss2EnemyAnimationTrigger += attackAnimationBoss2;
        boss2health.EnemyDeathAnimation += DeathAnimationBoss2;
    }
    private void OnDisable()
    {
        LiLBossGuyMovementStats.OnJumpUpdateAction -= JumpingAnimation;
        enemyProject.onEnemyBulletAnimationTrigger -= attackAnimation;
        LilbossguyStats.EnemyDeathAnimation -= deathAnimation;
        enemyProject.onBoss2EnemyAnimationTrigger -= attackAnimationBoss2;
        boss2health.EnemyDeathAnimation -= DeathAnimationBoss2;
    }
    void changeBool()
    {
        if (animatorController.GetBool("Jump") == true)
        {
            animatorController.SetBool("Jump",false);
        }
        if (animatorController.GetBool("attack") == true)
        {
            animatorController.SetBool("attack", false);
        }
        if (animatorController.GetBool("death") == true)
        {
            animatorController.SetBool("death", false);
        }
        
        if (animatorController.GetBool("Attack") == true)
        {
            animatorController.SetBool("Attack", false);
        }
        if (animatorController.GetBool("Death") == true)
        {
            animatorController.SetBool("Death", false);
        }
    }

    void attackAnimation()
    {
        animatorController.SetBool("attack", true);
        Invoke(nameof(changeBool),1f);
    }

    void deathAnimation()
    {
        animatorController.SetBool("death", true);
        Invoke(nameof(changeBool),1f);
    }
    void JumpingAnimation()
    {
      animatorController.SetBool("Jump", true);
      Invoke(nameof(changeBool),1f);
    }

    void attackAnimationBoss2()
    {
        animatorController.SetBool("Attack", true);
        Invoke(nameof(changeBool),1f);
    }
    
    void DeathAnimationBoss2()
    {
        Debug.Log("hellohi is this invoking?");
        animatorController.SetBool("Death", true);
        Invoke(nameof(changeBool),1f);
    }
}
