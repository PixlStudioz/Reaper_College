using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerPawn pawn;

    void Start()
    {
        pawn = GetComponent<PlayerPawn>();
    }

    void Update()
    {
        bool swapped = PlayerPrefs.GetInt("SwappedControls", 0) == 1;

        float moveDirection = 0;

        // LEFT / RIGHT movement (unchanged)
        if (Input.GetKey(KeyCode.LeftArrow))
            moveDirection = -1;
        else if (Input.GetKey(KeyCode.RightArrow))
            moveDirection = 1;

        pawn.Move(moveDirection);

        // 🔁 SWAPPED INPUT LOGIC
        if (!swapped)
        {
            // Normal controls
            if (Input.GetKeyDown(KeyCode.Z))
                pawn.Jump();

            if (Input.GetKeyDown(KeyCode.X))
                pawn.Attack();
        }
        else
        {
            // Inverted controls
            if (Input.GetKeyDown(KeyCode.X))
                pawn.Jump();

            if (Input.GetKeyDown(KeyCode.Z))
                pawn.Attack();
        }
    }
}