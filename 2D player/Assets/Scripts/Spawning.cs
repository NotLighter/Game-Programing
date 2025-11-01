using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawning : MonoBehaviour
{
    public GameObject dollar;
    
    void Start()
    {
        InvokeRepeating("SpawnCoins", 0f, 5f);
    }

    void SpawnCoins()
    {
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)); // bottom-left
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1)); // top-right

        GameObject aCoin = Instantiate(dollar);
        aCoin.transform.position = new Vector2(Random.Range(min.x,max.x), Random.Range(min.y, max.y));
    }
}
