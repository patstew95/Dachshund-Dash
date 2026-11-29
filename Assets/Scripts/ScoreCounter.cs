using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreCounter : MonoBehaviour
{
   [Header("Dynamic")]
    public int score = 0;                               

    private float distance = 0;
    private TextMeshProUGUI uiText;

    void Start() {
        uiText = GetComponent<TextMeshProUGUI>();
    }

    void Update() {
        if (!GameManager.S.gameOver) {
            distance += GameManager.S.speed * Time.deltaTime;  
        }
        int total = score + (int)distance;
        uiText.text = "Score: " + total;

        if (total > HighScore.score) {                  
            HighScore.score = total;
        }
    }
}

