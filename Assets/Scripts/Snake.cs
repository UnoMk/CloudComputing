using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Unity.VisualScripting;
using TMPro;

public class Snake : MonoBehaviour
{
    private Vector2 direction = Vector2.right;

    private List<Transform> segments;

    public Transform segmentPrefab;

    public TMP_Text scoreText;
    private int score;

    private void Start()
    {
        segments = new List<Transform>();
        segments.Add(this.transform);

        score = 0;
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = "Score: " + score;
    }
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
        for (int i = segments.Count - 1; i > 0; i--)
        {
            segments[i].position = segments[i - 1].position;
        }

        this.transform.position = new Vector3(
            Mathf.Round(this.transform.position.x) + direction.x,
            Mathf.Round(this.transform.position.y) + direction.y,
            0.0f
        );
    }

    private void Grow()
    {
        Transform segment = Instantiate(this.segmentPrefab);
        segment.position = segments[segments.Count - 1].position;

        segments.Add(segment);
    }

    private void ResetState()
    {
        DatabaseManager database = FindFirstObjectByType<DatabaseManager>();

        if (database != null)
        {
            database.SaveHighScore(score);
        }

        for (int i = 1; i < segments.Count; i++)
        {
            Destroy(segments[i].gameObject);
        }

        segments.Clear();
        segments.Add(this.transform);

        score = 0;
        UpdateScore();

        this.transform.position = Vector3.zero;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Food")
        {
            Grow();

            score += 10;
            UpdateScore();
        }
        else if (other.tag == "Obstacle")
        {
            ResetState();
        }
    }
}
