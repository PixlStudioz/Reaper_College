using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public int health = 3;

    public abstract void Move();

    public virtual void TakeDamage(int amount)
    {
        health -= amount;
    }
}