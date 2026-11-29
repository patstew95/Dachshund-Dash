using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HighScore : MonoBehaviour
{
    static public int score = 0;

    private TextMeshProUGUI uiText;

    void Awake() {
        if (PlayerPrefs.HasKey("HighScore")) {          
            score = PlayerPrefs.GetInt("HighScore");
        }
        PlayerPrefs.SetInt("HighScore", score);
    }

    void Start() {
        uiText = GetComponent<TextMeshProUGUI>();
    }

    void Update() {
        uiText.text = "High Score: " + score;
        if (score > PlayerPrefs.GetInt("HighScore")) { 
            PlayerPrefs.SetInt("HighScore", score);
        }
    }
}
