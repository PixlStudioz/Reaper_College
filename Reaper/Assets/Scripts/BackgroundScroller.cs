using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    public Transform bg1;
    public Transform bg2;
    public float scrollSpeed = 2f;

    private float spriteWidth;

    void Start()
    {
        spriteWidth = bg1.GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        bg1.position += Vector3.left * scrollSpeed * Time.deltaTime;
        bg2.position += Vector3.left * scrollSpeed * Time.deltaTime;

        // If bg1 goes off screen, move it to the right of bg2
        if (bg1.position.x <= -spriteWidth)
        {
            bg1.position = new Vector3(bg2.position.x + spriteWidth, bg1.position.y, bg1.position.z);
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