using UnityEngine;

public class InfiniteVerticalBackground : MonoBehaviour
{
    public Transform bg1;
    public Transform bg2;
    public float scrollSpeed = 2f;

    private float spriteHeight;

    void Start()
    {
        spriteHeight = bg1.GetComponent<SpriteRenderer>().bounds.size.y;
    }

    void Update()
    {
        bg1.position += Vector3.down * scrollSpeed * Time.deltaTime;
        bg2.position += Vector3.down * scrollSpeed * Time.deltaTime;

        // If bg1 goes off the bottom, move it above bg2
        if (bg1.position.y <= -spriteHeight)
        {
            bg1.position = new Vector3(
                bg2.position.x,
                bg2.position.y + spriteHeight,
                bg1.position.z
            );

            Swap(ref bg1, ref bg2);
        }
    }

    void Swap(ref Transform a, ref Transform b)
    {
        Transform temp = a;
        a = b;
        b = temp;
    }
}