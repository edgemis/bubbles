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
    [SerializeField] private Button infoButton;
    [SerializeField] private Button infoObject;


    private float highScore;

    private void Awake() 
    { 
        highScore = PlayerPrefs.GetFloat(HIGH_SCORE_PREF);
        scoreText.text = "High Score: " + highScore;
        playButton.onClick.AddListener(HandlePlayClicked);
        infoButton.onClick.AddListener(HandleInfoClicked);
        infoObject.gameObject.SetActive(false);
        infoObject.onClick.AddListener(CloseInfo);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
        infoButton.onClick.RemoveListener(HandleInfoClicked);
    }

    private void HandlePlayClicked()
    {
        SceneManager.LoadScene(GAME_SCENE);
    }

    private void HandleInfoClicked()
    {
        infoObject.gameObject.SetActive(true);
    }

    private void CloseInfo()
    {
        infoObject.gameObject.SetActive(false);
    }
}