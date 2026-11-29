using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    static public GameManager S;                        

    [Header("Inscribed")]
    public float startSpeed = 8f;
    public float speedIncrease = 0.1f;                  // b
    public GameObject gameOverText;

    [Header("Dynamic")]
    public float speed;
    public bool gameOver = false;

    void Awake() {
        S = this;
    }

    void Start() {
        speed = startSpeed;
        gameOverText.SetActive(false);                  // c
    }

    void Update() {
        if (gameOver) return;
        speed += speedIncrease * Time.deltaTime;
    }

    public void GameOver() {
        gameOver = true;
        gameOverText.SetActive(true);
        Invoke("Restart", 2f);                           // d
    }

    void Restart() {
        SceneManager.LoadScene("_Scene_0");             // e
    }
}
