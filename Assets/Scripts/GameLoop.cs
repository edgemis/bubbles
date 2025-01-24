using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameLoop : MonoBehaviour
{
    private const int MAX_BUBBLES = 200;
    public static GameLoop Instance { get; private set; }

    [SerializeField] private List<WeightedBubble> bubblePrefabs;  
    [SerializeField] private List<Transform> spawnPoints;
    [SerializeField] private TextMeshProUGUI scoreText; 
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
    private float step;
    private static float score;
    private Boolean active;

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
        playButton.onClick.AddListener(HandlePlayClicked);
    }

    private void OnDestroy() 
    { 
        playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void HandlePlayClicked()
    {
        Debug.Log("Click");
        SceneManager.LoadScene("Game");
    }

    private void Start()
    {
        active = true;
        gameOverObject.SetActive(false);
        spawnDelay = spawnDelayMax;
    }

    private void UpdateHUD()
    {
        scoreText.text = "Score: " + score.ToString();
        timerText.text = "Time: " + ((int)time).ToString();
    }

    public void AddScore(float points)
    {
        score += (int)points;
    }

    public void GameOver()
    {
        gameOverObject.SetActive(true);
        active = false;
    }

    public void RemoveBubble(Bubble bubble)
    {
        bubbles.Remove(bubble);
        Destroy(bubble.gameObject);
    }

    void Update()
    {
        var dt = Time.deltaTime;
        if (active) time += dt;
        timer += dt;

        UpdateHUD();

        if (timer > spawnDelay && bubbles.Count < MAX_BUBBLES)
        {
            spawnDelay -= spawnStep;
            spawnDelay = Math.Max(spawnDelay, spawnDelayMin);
            var rng = UnityEngine.Random.Range(0, spawnPoints.Count);
            var bubble = Instantiate(PickBubble(), spawnPoints[rng]);
            bubbles.Add(bubble);
            timer = 0;
        }
    }


    private Bubble PickBubble()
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
                bubble = weight.BubblePrefab;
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
    }
