using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    [SerializeField] private AudioSource walkaudioSource;
    [SerializeField] private AudioSource JumpAudionSource;
    [SerializeField] private AudioSource AttackAudioSource;
    [SerializeField] private AudioSource BossAttackEffect;
    [SerializeField] private AudioSource BosswalkEffect;
    [SerializeField] private AudioSource LevelOne;
    [SerializeField] private AudioSource Level2;
    [SerializeField] private AudioListener KillallAudio;
    private int soundRandomiser;
    private void OnEnable()
    {
        PlayerController.OnPlayerWalking += WalkingHandler;
        PlayerController.OnPlayerJump += JumpSoundHandler;
        PlayerController.OnDeath += killAudio;
        PlatformerSpawner.level1active += Level1SoundHandler;
        PlatformerSpawner.level2activespawn += Level2SoundHandler;
        UiController.restartingGameAudio += restartAudio;
        enemyProject.onBoss1EnemyAnimationSound += BossshootSound;
        enemyProject. onBoss2EnemyAnimationSound += BossshootSound;
        PlayerShootingTest.PlayerShootSoundTrigger += shootSound;
        GameManger.Resumemusictrigger += restartAudio;
        GameManger.pausemusictrigger += killAudio;

    }

    private void OnDisable()
    {
        PlayerController.OnPlayerWalking -= WalkingHandler;
        PlayerController.OnPlayerJump -= JumpSoundHandler;
        PlayerController.OnDeath -= killAudio;
        PlatformerSpawner.level1active -= Level1SoundHandler;
        PlatformerSpawner.level2activespawn -= Level2SoundHandler;
        UiController.restartingGameAudio += restartAudio;
        enemyProject.onBoss1EnemyAnimationSound -= BossshootSound;
        enemyProject. onBoss2EnemyAnimationSound -= BossshootSound;
        PlayerShootingTest.PlayerShootSoundTrigger -= shootSound;
        GameManger.Resumemusictrigger -= restartAudio;
        GameManger.pausemusictrigger -= killAudio;
    }

    private void Level1SoundHandler()
    {
        LevelOne.Play();
        Level2.Stop();
    }
    
    private void Level2SoundHandler()
    {
        Level2.Play();
        LevelOne.Stop();
    }


    private void JumpSoundHandler()
    {
        JumpAudionSource.Play();
    }

    private void WalkingHandler()
    {
       walkaudioSource.Stop();
       StartCoroutine(startwalking());
    }

    void restartAudio()
    {
        AudioListener.volume = 1;
    }

    void killAudio()
    {
        AudioListener.volume = 0;
    }

    void BossshootSound()
    {
        BossAttackEffect.Play();
    }

    void shootSound()
    {
        AttackAudioSource.Play();
    }

    IEnumerator startwalking()
    {
        yield return new WaitForSeconds(1f);
        walkaudioSource.Play();
    }
}
