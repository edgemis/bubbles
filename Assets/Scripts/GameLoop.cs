using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameLoop : MonoBehaviour
{
    [SerializeField]
    private List<Bubble> bubblePrefabs;  
    [SerializeField]
    private Transform gameArea;

    private float time;
        private float timer;

    void Update()
    {
        var dt = Time.deltaTime;
        time += dt;
        timer += dt;

        if (timer > 3)
        {
            var rng = Random.Range(0, bubblePrefabs.Count);
            Instantiate(bubblePrefabs[rng], transform);
            timer = 0;
        }
    }
}
