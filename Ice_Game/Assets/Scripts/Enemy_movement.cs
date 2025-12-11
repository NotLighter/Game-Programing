using UnityEngine;

public class Enemy_movement : MonoBehaviour
{
    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3f;
    public float patrolRange = 3f;

    [Header("Detection")]
    public float detectionRadius = 6f;

    private Vector2 startPos;
    private bool movingRight = true;

    private Transform player;
    private Rigidbody2D rb;
    private Animator anim;

    private string AnimationState = "AnimationState";

    enum EnemyStates
    {
        Idle = 0,
        Move = 1
    }

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRadius)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }

        UpdateAnimation();
    }

    // -----------------------
    // Patrol Left ↔ Right
    // -----------------------
    void Patrol()
    {
        float leftLimit = startPos.x - patrolRange;
        float rightLimit = startPos.x + patrolRange;

        if (movingRight)
        {
            rb.velocity = new Vector2(patrolSpeed, rb.velocity.y);

            if (transform.position.x >= rightLimit)
                movingRight = false;
        }
        else
        {
            rb.velocity = new Vector2(-patrolSpeed, rb.velocity.y);

            if (transform.position.x <= leftLimit)
                movingRight = true;
        }

        // Sprite flip
        transform.localScale = new Vector3(movingRight ? 1 : -1, 1, 1);
    }

    // -----------------------
    // Chase Player
    // -----------------------
    void ChasePlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.velocity = new Vector2(direction * chaseSpeed, rb.velocity.y);

        // Flip sprite toward player
        transform.localScale = new Vector3(direction, 1, 1);
    }

    // -----------------------
    // Player Death on Touch → Exit Game
    // -----------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // stop Play Mode
#else
            Application.Quit(); // quit game build
#endif
        }
    }

    // -----------------------
    // Animation Update
    // -----------------------
    void UpdateAnimation()
    {
        if (Mathf.Abs(rb.velocity.x) > 0.1f)
            anim.SetInteger(AnimationState, (int)EnemyStates.Move);
        else
            anim.SetInteger(AnimationState, (int)EnemyStates.Idle);
    }

    // Draw detection radius in editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
