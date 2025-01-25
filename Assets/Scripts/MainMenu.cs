using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private const string HIGH_SCORE_PREF = "high_score";
    private const string GAME_SCENE = "Game";

    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private Button playButton;

    private float highScore;

    private void Awake() 
    { 
        highScore = PlayerPrefs.GetFloat(HIGH_SCORE_PREF);
        scoreText.text = "High Score: " + highScore;
        playButton.onClick.AddListener(HandlePlayClicked);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void HandlePlayClicked()
    {
        SceneManager.LoadScene(GAME_SCENE);
    }
}