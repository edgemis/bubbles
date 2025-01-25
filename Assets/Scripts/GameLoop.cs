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
    public static GameLoop Instance { get; private set; }

    [SerializeField] private List<WeightedBubble> bubblePrefabs;  
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;  
    [SerializeField] private TextMeshProUGUI timerText; 
    [SerializeField] private Button playButton;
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
        highScore = PlayerPrefs.GetFloat("high_score");
        highScoreText.text = "High Score: " + highScore;
        playButton.onClick.AddListener(HandlePlayClicked);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void HandlePlayClicked()
    {
        //Debug.Log("Click");
        SceneManager.LoadScene("Game");
    }

    private void Start()
    {
        gameActive = true;
        gameOverObject.SetActive(false);
        spawnDelay = spawnDelayMax;
        spawnDelayMultiplier = 1;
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
            PlayerPrefs.SetFloat("high_score", score);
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


    void Update()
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
                if (spawnDelay <= spawnDelayMin) 
                    {
                        spawnDelayMultiplier *= 0.9f;
                        if (spawnDelayMax * spawnDelayMultiplier < spawnDelayMin) spawnDelayMultiplier = 0.25f;
                        spawnDelay = spawnDelayMax * spawnDelayMultiplier;
                        foreach (var bub in bubblePrefabs.Where(x => x.BubblePrefab.Score < 0))
                        {
                            bub.IncreaseWeight((int)(popCount / 2f));
                            popCount = 0;
                        }
                    }
            }
            //Debug.Log(spawnDelay);

            var bubble = CreateBubble();
            bubbles.Add(bubble);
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
                var rng2 = UnityEngine.Random.Range(0, spawnPoints.Count);
                bubble = Instantiate( weight.BubblePrefab, spawnPoints[rng2]);
                bubble.Init(() => { weight.IncreaseWeight(1);});
                break;
            }
        }
        return bubble;
    }

}


    [Serializable]
    public class WeightedBubble
    {
        [SerializeField] private Bubble bubblePrefab;  
        [SerializeField] private int weight;

        public Bubble BubblePrefab{ get {return bubblePrefab; }}
        public int Weight{ get {return weight; }}

        public void IncreaseWeight(int i)
        {
            weight += i;
        }
    }
