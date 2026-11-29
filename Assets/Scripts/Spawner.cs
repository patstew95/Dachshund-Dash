using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
   [Header("Inscribed")]
    public GameObject gnomePrefab;
    public GameObject birdPrefab;
    public GameObject treatPrefab;
    public float secondsBetweenSpawns = 1.5f;

    void Start() {
        Invoke("Spawn", 2f);                                
    }

    void Spawn() {
        if (GameManager.S.gameOver) return;

        GameObject prefab;
        float r = Random.value;                         
        if (r < 0.4f) {
            prefab = gnomePrefab;
        } else if (r < 0.7f) {
            prefab = birdPrefab;
        } else {
            prefab = treatPrefab;
        }

        GameObject go = Instantiate<GameObject>(prefab);    
        Vector3 pos = go.transform.position;
        pos.x = transform.position.x;
        go.transform.position = pos;

        Invoke("Spawn", secondsBetweenSpawns);              
    }
}
