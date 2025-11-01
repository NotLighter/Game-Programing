using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour


{
    public Vector2 move;
    public float speed = 1f;
    public bool toggle = true;
    public SpriteRenderer spriteRenderer;

    // Update is called once per frame
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (transform.position.x <= -8)
        {
            toggle = false ;
        }
        if (transform.position.x >= 0)
        {
            toggle = true;
        }
        if (toggle == true)
        {
            move = transform.position;
            move.x = move.x - speed * Time.deltaTime;
            transform.position = move;
            spriteRenderer.flipX = false;
        }
        if (toggle == false)
        {
            move = transform.position;
            move.x = move.x + speed * Time.deltaTime;
            transform.position = move;
            spriteRenderer.flipX = true;
        }

    }
}

