using System;
using UnityEngine;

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
