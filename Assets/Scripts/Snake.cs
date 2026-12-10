using UnityEngine;
using UnityEngine.InputSystem;

public class Snake : MonoBehaviour
{
    private Vector2 direction = Vector2.right;

    private void Update()
    {
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            direction = Vector2.up;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame) { direction = Vector2.down; }
        else if (Keyboard.current.dKey.wasPressedThisFrame) { direction = Vector2.right; }
        else if (Keyboard.current.aKey.wasPressedThisFrame) { direction = Vector2.left; }
    }

    private void FixedUpdate()
    {
        this.transform.position = new Vector3(
            Mathf.Round(this.transform.position.x) + direction.x,
            Mathf.Round(this.transform.position.y) + direction.y,
            0.0f
        );

    }
}
