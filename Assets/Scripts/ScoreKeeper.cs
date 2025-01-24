using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class ScoreKeeper
{
    private static float score;

    public static float GetScore()
    {
        return score;
    }

    public static void AddScore(float points)
    {
        score += points;
    }

}
