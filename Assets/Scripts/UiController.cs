using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;

public class UiController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreTextMesh;
    [SerializeField] private TextMeshProUGUI Beaten;
    public delegate void restartGameAudio(); 
    public static event restartGameAudio restartingGameAudio;
    public delegate void restartGameLevels(); 
    public static event restartGameLevels restartingGameLevel;
    private void OnEnable()
    {
        GameManger.OnScoreUpdateAction += OnScoreUpdateAction;
        GameManger.levelsBeatenAction += LevelsBeatenUpdate;
    }
    
    private void OnDisable()
    {
        GameManger.OnScoreUpdateAction -= OnScoreUpdateAction;
        GameManger.levelsBeatenAction -= LevelsBeatenUpdate;
    }
    private void OnScoreUpdateAction(int score)
    {
        scoreTextMesh.text = score + "";// pulls score from game manager
    }
    private void LevelsBeatenUpdate(int levelsBeaten)
    {
        Beaten.text= levelsBeaten + "";
    }
    public void ReplayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        restartingGameAudio?.Invoke();
        restartingGameLevel?.Invoke();
        // reloads the scene
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
