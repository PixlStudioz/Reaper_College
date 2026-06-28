using UnityEngine;
using System.Collections;

public class EnemyPawn : MonoBehaviour
{
    private bool isDead = false;
    public DeathHurtbox deathHurtbox;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float chaseRange = 10f;
    public float attackRange = 1.2f;

    [Header("Combat")]
    public int damage = 10;
    public float hitStunTime = 0.5f;

    [Header("Respawn")]
    public Transform[] respawnPoints;
    public Transform[] spawnPoints;

    [Header("Wander")]
    public float wanderRadius = 3f;
    public float wanderSpeed = 1.5f;
    public float wanderWaitTime = 1f;

    private Transform player;
    private Rigidbody2D rb;
    private bool isStunned;
    private Vector2 spawnOrigin;
    private Vector2 wanderTarget;
    private bool isWandering;
    private float waitTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        spawnOrigin = transform.position;

        PickNewWanderPoint();
    }

    void Update()
    {
        if (isDead) return;
        if (isStunned || player == null) return;

        FacePlayer();

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            ChasePlayer();
        }
        else
        {
            Wander();
        }
    }

    void ChasePlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerHealth>()?.TakeDamage(damage);
        }
    }

    public void TakeHit(Vector2 knockback)
    {
        if (isStunned) return;

        StartCoroutine(StunAndRespawn());
        rb.linearVelocity = knockback;
    }
    public void Die()
    {
        if (isDead) return;
        ScoreManager.Instance.AddScore(100);
        StartCoroutine(DeathRoutine());
    }

    void PickNewWanderPoint()
    {
        Vector2 randomPoint = spawnOrigin + Random.insideUnitCircle * wanderRadius;
        wanderTarget = randomPoint;
    }

    void Wander()
    {
        float distance = Vector2.Distance(transform.position, wanderTarget);

        if (distance < 0.2f)
        {
            rb.linearVelocity = Vector2.zero;
            waitTimer += Time.deltaTime;

            if (waitTimer >= wanderWaitTime)
            {
                waitTimer = 0f;
                PickNewWanderPoint();
            }

            return;
        }

        Vector2 direction = (wanderTarget - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * wanderSpeed;
    }
    System.Collections.IEnumerator StunAndRespawn()
    {
        isStunned = true;

        yield return new WaitForSeconds(hitStunTime);

        Respawn();
        isStunned = false;
    }
    IEnumerator DeathRoutine()
    {
        isDead = true;

        rb.linearVelocity = Vector2.zero;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        deathHurtbox.Activate();

        yield return new WaitForSeconds(0.2f);

        deathHurtbox.Deactivate();

        yield return new WaitForSeconds(0.8f);

        Respawn();
    }
    void Respawn()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No spawn points assigned!");
            return;
        }

        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];

        transform.position = spawn.position;

        GetComponent<SpriteRenderer>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        rb.linearVelocity = Vector2.zero;

        isDead = false;
    }
    void FacePlayer()
    {
        if (player == null) return;

        float direction = player.position.x - transform.position.x;

        if (direction > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (direction < 0)
            transform.localScale = new Vector3(1, 1, 1);
    }
}