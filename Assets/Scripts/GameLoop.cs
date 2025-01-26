using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameLoop : MonoBehaviour
{
    private const int MAX_BUBBLES = 200;
    private const string HIGH_SCORE_PREF = "high_score";
    private const string GAME_SCENE = "Game";
    private const string MAIN_SCENE = "Main";

    public static GameLoop Instance { get; private set; }

    [SerializeField] private List<WeightedBubble> bubblePrefabs;  
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;  
    [SerializeField] private TextMeshProUGUI timerText; 
    [SerializeField] private Button playButton;
    [SerializeField] private Button returnButton;
    [SerializeField] private GameObject gameOverObject;
    [SerializeField] private float spawnDelayMax;
    [SerializeField] private float spawnDelayMin;
    [SerializeField] private float spawnStep;

    private List<Bubble> bubbles = new();
    private float time;
    private float spawnDelay;
    private float timer;
    private float score;
    private float highScore;
    private bool gameActive;
    private float spawnDelayMultiplier;
    private int popCount;

    private void Awake() 
    { 
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
        highScore = PlayerPrefs.GetFloat(HIGH_SCORE_PREF);
        highScoreText.text = "High Score: " + highScore;
        playButton.onClick.AddListener(HandlePlayClicked);
        returnButton.onClick.AddListener(HandleReturnClicked);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
        returnButton.onClick.RemoveListener(HandleReturnClicked);
    }

    private void Start()
    {
        gameActive = true;
        gameOverObject.SetActive(false);
        spawnDelay = spawnDelayMax;
        spawnDelayMultiplier = 1;
    }

    private void HandlePlayClicked()
    {
        SceneManager.LoadScene(GAME_SCENE);
    }

    private void HandleReturnClicked()
    {
        SceneManager.LoadScene(MAIN_SCENE);
    }

    private void UpdateHUD()
    {
        scoreText.text = "Score: " + score.ToString();
        timerText.text = "Time: " + ((int)time).ToString();
    }

    public void AddScore(float points)
    {
        popCount += 1;
        score += (int)points;
    }

    public void GameOver()
    {
        if (score > highScore)
        {
            PlayerPrefs.SetFloat(HIGH_SCORE_PREF, score);
            highScoreText.text = "New High Score!";
            highScoreText.GetComponent<Animator>().enabled = true;
        } 
        else highScoreText.GetComponent<Animator>().enabled = false;
        gameOverObject.SetActive(true);
        gameActive = false;
    }

    public void RemoveBubble(Bubble bubble)
    {
        bubbles.Remove(bubble);
        Destroy(bubble.gameObject);
    }

    public void RemoveBad()
    {
        List<Bubble> toRemove = new();
        foreach (var bub in bubbles)
        {
            if (bub.Score < 0)
            {
                toRemove.Add(bub);
            }
        }
        foreach (var bub in toRemove) bub.StartBurst();
    }

    private void Update()
    {
        var dt = Time.deltaTime;
        if (gameActive) time += dt;
        timer += dt;

        UpdateHUD();

        if (timer > spawnDelay && bubbles.Count < MAX_BUBBLES)
        {
            if (!gameActive) spawnDelay = 0.2f;
            else
            {
                spawnDelay -= spawnStep;
                if (spawnDelay < spawnDelayMin) 
                {
                    spawnDelayMultiplier *= 0.9f;
                    if (spawnDelayMax * spawnDelayMultiplier < spawnDelayMin) spawnDelayMultiplier = 0.25f;
                    spawnDelay = spawnDelayMax * spawnDelayMultiplier;
                    foreach (var bub in bubblePrefabs.Where(x => x.BubblePrefab.Score < 0))
                    {
                        bub.IncreaseWeight((int)(popCount / 2f));
                    }
                    popCount = 0;
                }
            }
            var bubble = CreateBubble();
            if (bubble != null) bubbles.Add(bubble);
            timer = 0;
        }
    }

    private Bubble CreateBubble()
    {
        Bubble bubble = null;
        var weightSum = 0;
        foreach (var item in bubblePrefabs)
        {
            weightSum += item.Weight;
        }
        var rng = UnityEngine.Random.Range(0, weightSum);
        foreach(var weight in bubblePrefabs)
        {
            rng -= weight.Weight;
            if (rng < 0)
            {
                if (weight.BubblePrefab.Grass && bubbles.Where(x => x.Grass).Count() > 0) break;
                var rng2 = UnityEngine.Random.Range(0, spawnPoints.Count);
                bubble = Instantiate( weight.BubblePrefab, spawnPoints[rng2]);
                bubble.Init(() => { weight.IncreaseWeight(1);});
                break;
            }
        }
        return bubble;
    }
}
