using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    public int damage = 10;
    public Vector2 knockback = new Vector2(5f, 2f);

    private bool activeHitbox;
    private bool hasHit;

    private Collider2D hitboxCollider;

    void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>();
    }

    public void SetActive(bool state)
    {
        activeHitbox = state;
        hasHit = false;
    }

    void Update()
    {
        if (!activeHitbox || hasHit) return;

        // Check everything inside hitbox every frame
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, hitboxCollider.bounds.size, 0f);

        foreach (var other in hits)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyPawn enemy = other.GetComponentInParent<EnemyPawn>();

                if (enemy != null)
                {
                    Debug.Log("Enemy should die now");
                    enemy.Die();

                    hasHit = true;
                    break;
                }
            }
        }
    }
}