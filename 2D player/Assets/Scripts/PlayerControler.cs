using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    public float speed = 3.0f;
    public Vector2 movement = new Vector2();

    string AnimationState = "AnimationState";
    Rigidbody2D rigidbody;
    Animator animator;

    enum PlayerStates
    {
        WalkRight = 3,
        WalkLeft = 2,
        WalkForward = 4,
        WalkBackward = 1,
        Ideal = 0,

    }

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        rigidbody.velocity = movement * speed;
        UpdateStates();

    }
    private void UpdateStates()
    {
        if (movement.x > 0)
        {
            animator.SetInteger(AnimationState, (int)PlayerStates.WalkRight);
        }
        else if (movement.x < 0)
        {
            animator.SetInteger(AnimationState, (int)PlayerStates.WalkLeft);
        }
        else if (movement.y > 0)
        {
            animator.SetInteger(AnimationState, (int)PlayerStates.WalkForward);
        }
        else if (movement.y < 0)
        {
            animator.SetInteger(AnimationState, (int)PlayerStates.WalkBackward);
        }
        else
        {
            animator.SetInteger(AnimationState, (int)PlayerStates.Ideal);
        }
    }
}
