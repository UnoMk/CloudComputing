using UnityEngine;
using UnityEngine.InputSystem;

public class Snake : MonoBehaviour
{
    private Vector2 direction = Vector2.right;

    public float moveInterval = 0.1f;
    private float moveTimer;

    private void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            direction = Vector2.up;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame) { direction = Vector2.down; }
        else if (Keyboard.current.dKey.wasPressedThisFrame) { direction = Vector2.right; }
        else if (Keyboard.current.aKey.wasPressedThisFrame) { direction = Vector2.left; }

        moveTimer += Time.deltaTime;

        if (moveTimer < moveInterval)
            return;

        moveTimer = 0f;

        this.transform.position = new Vector3(
            Mathf.Round(this.transform.position.x) + direction.x,
            Mathf.Round(this.transform.position.y) + direction.y,
            0.0f
        );
    }
}
