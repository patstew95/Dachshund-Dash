using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundScroller : MonoBehaviour
{
 void Update() {
        if (GameManager.S.gameOver) return;

        Vector3 pos = transform.position;              
        pos.x -= GameManager.S.speed * Time.deltaTime;
        if (pos.x <= -40) {                              
            pos.x += 80;
        }
        transform.position = pos;
    }
}
