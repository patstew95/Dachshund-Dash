using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dachshund : MonoBehaviour {
    [Header("Inscribed")]
    public float jumpSpeed = 7f;

    [Header("Dynamic")]
    public bool onGround = false;

    private Rigidbody rigid;
    private ScoreCounter scoreCounter;

    void Start() {
        rigid = GetComponent<Rigidbody>();
        GameObject scoreGO = GameObject.Find("ScoreCounter");      
        scoreCounter = scoreGO.GetComponent<ScoreCounter>();
    }

    void Update() {
        if (GameManager.S.gameOver) return;

        // hop
        if (Input.GetKeyDown(KeyCode.Space) && onGround) {         
            rigid.velocity = new Vector3(0, jumpSpeed, 0);
            onGround = false;
        }

        // duck
        if (Input.GetKey(KeyCode.DownArrow)) {                     
            transform.localScale = new Vector3(1, 0.5f, 1);
        } else {
            transform.localScale = Vector3.one;
        }
    }

    void OnCollisionEnter(Collision coll) {
        GameObject collidedWith = coll.gameObject;                
        if (collidedWith.CompareTag("Ground")) {
            onGround = true;
        }
        if (collidedWith.CompareTag("Obstacle")) {
            GameManager.S.GameOver();
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Treat")) {                           
            scoreCounter.score += 10;
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Obstacle")) {
            GameManager.S.GameOver();
        }
    }
}
