using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreView : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI text;
    void Update()
    {
        text.text = ScoreKeeper.GetScore().ToString();
    }
}
