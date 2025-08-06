using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using SimpleJSON;
using Unity.VisualScripting;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI DeathScreenText;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private GameObject normalUiScreen;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private GameObject GameEngine;
    [SerializeField] private GameObject  pauseMenu;
    private PlayerController pc;
    private bool GameIsPaused;
    private int LevelsPassed;
    private int finalScore;
    public int Score { get; private set; } = 0;
    public delegate void ScoreUpdateAction(int score);
    public static event ScoreUpdateAction OnScoreUpdateAction;
    public delegate void levelsBeaten(int levelsbeaten);
    public static event  levelsBeaten levelsBeatenAction;
    public delegate void pausemusic();
    public static event pausemusic pausemusictrigger;
    public delegate void Resumemusic();
    public static event Resumemusic Resumemusictrigger;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        LevelsPassed = 0;
    }

    private void OnEnable()
    {
        Platform.OnPlatformLeave += ExitPlatform;
        LilbossguyStats.EnemyDeath += BossDeathIncrementation;
        boss2health.EnemyDeath += BossDeathIncrementation;
        UiController.restartingGameLevel += restartLevelCound;
    }

    private void OnDisable()
    {
        Platform.OnPlatformLeave -= ExitPlatform;
        LilbossguyStats.EnemyDeath -= BossDeathIncrementation;
        boss2health.EnemyDeath -= BossDeathIncrementation;
        UiController.restartingGameLevel -= restartLevelCound;
    }

    void restartLevelCound()
    {
        LevelsPassed = 0;
    }
    private void ExitPlatform(Platform platform)
    {
        Debug.Log(LevelsPassed);
        Score++; // this updates the score when the player exit the platforms 
        OnScoreUpdateAction?.Invoke(Score);
    }

    public void GameOver()
    {
        deathScreen.SetActive(true); // will activate the deathscreen
        normalUiScreen.SetActive(false); // will deactivate the normal ui and player
        playerModel.SetActive(false);
        if (LevelsPassed == 0)
        {
            finalScore = Score;
        }
        else
        {
            finalScore = Score * LevelsPassed;
            
        }
      
        DeathScreenText.text = finalScore.ToString();
    }

    private void BossDeathIncrementation()
    {
        LevelsPassed++;
        levelsBeatenAction?.Invoke(LevelsPassed);
     
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        normalUiScreen.SetActive(true); // will deactivate the normal ui and player
        playerModel.SetActive(true);
        pauseMenu.SetActive(false);
        Resumemusictrigger?.Invoke();
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void Pause()
    {
        normalUiScreen.SetActive(false); // will deactivate the normal ui and player
        playerModel.SetActive(false);
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        pausemusictrigger?.Invoke();
        GameIsPaused = true;
    }
    
}
