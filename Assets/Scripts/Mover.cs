using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour
{
   void Update() {
        if (GameManager.S.gameOver) return;

        Vector3 pos = transform.position;
        pos.x -= GameManager.S.speed * Time.deltaTime;
        transform.position = pos;

        if (transform.position.x < -20) {                  
            Destroy(this.gameObject);
        }
    }
}
