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
    [SerializeField] private TextMeshProUGUI scoreText; 
    [SerializeField] private Button playButton;

    private float highScore;

    private void Awake() 
    { 
        highScore = PlayerPrefs.GetFloat("high_score");
        scoreText.text = "High Score: " + highScore;
        playButton.onClick.AddListener(HandlePlayClicked);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void HandlePlayClicked()
    {
        SceneManager.LoadScene("Game");
    }
}