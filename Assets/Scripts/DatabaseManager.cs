using Firebase.Database;
using UnityEngine;
using TMPro;
using System.Collections;
using System;
using Firebase.Auth;

public class DatabaseManager : MonoBehaviour
{
    public TMP_Text NameText;
    public TMP_Text HighScoreText;
    public TMP_Text LeaderboardEntries;

    private string userID;
    private DatabaseReference dbReference;
    private FirebaseAuth auth;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;

        if (auth.CurrentUser != null)
        {
            userID = auth.CurrentUser.UserId;
            Debug.Log("Database using User ID: " + userID);
        }
        else
        {
            Debug.LogWarning("No user is logged in!");
        }

        dbReference = FirebaseDatabase.GetInstance(
            "https://advanced-technology-5452a-default-rtdb.europe-west1.firebasedatabase.app/"
        ).RootReference;
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator GetName(Action<string> onCallback)
    {
        var userNameData = dbReference
            .Child("users")
            .Child(userID)
            .Child("name")
            .GetValueAsync();

        yield return new WaitUntil(() => userNameData.IsCompleted);

        if (userNameData.IsFaulted)
        {
            Debug.LogError("Failed to retrieve username: " +
                userNameData.Exception);
            yield break;
        }

        if (userNameData.IsCanceled)
        {
            Debug.LogError("Username request was cancelled.");
            yield break;
        }

        DataSnapshot snapshot = userNameData.Result;

        if (snapshot.Exists)
        {
            onCallback.Invoke(snapshot.Value.ToString());
        }
        else
        {
            Debug.LogWarning("No username found for this account.");
        }
    }

    private IEnumerator GetHighScore()
    {
        var highScoreData = dbReference
            .Child("users")
            .Child(userID)
            .Child("highScore")
            .GetValueAsync();

        yield return new WaitUntil(() => highScoreData.IsCompleted);

        if (highScoreData.IsFaulted || highScoreData.IsCanceled)
        {
            Debug.LogError("Failed to load high score: " + highScoreData.Exception);
            yield break;
        }

        int highScore = 0;

        if (highScoreData.Result.Exists)
        {
            highScore = Convert.ToInt32(highScoreData.Result.Value);
        }

        HighScoreText.text = "High Score: " + highScore;
    }

    public void GetUserInfo()
    {
        Debug.Log("GetUserInfo called. Current UID: " + userID);

        if (auth.CurrentUser == null || string.IsNullOrEmpty(userID))
        {
            Debug.LogWarning("Please log in first!");
            return;
        }

        StartCoroutine(GetName((string name) =>
        {
            NameText.text = "Name: " + name;
        }));

        StartCoroutine(GetHighScore());

        StartCoroutine(GetLeaderboard());
    }


    public void SetUserID(string id)
    {
        userID = id;

        Debug.Log("UID assigned to DatabaseManager: " + userID);
    }

    public void SetMenuTextReferences(TMP_Text nameText, TMP_Text highScoreText, TMP_Text leaderboardEntries)
    {
        NameText = nameText;
        HighScoreText = highScoreText;
        LeaderboardEntries = leaderboardEntries;
    }

    public void ClearUserInfo()
    {
        userID = null;

        if (NameText != null)
        {
            NameText.text = "Name:";
        }

        if (HighScoreText != null)
        {
            HighScoreText.text = "High Score:";
        }
    }

    public void SaveHighScore(int score)
{
    if (auth.CurrentUser == null || string.IsNullOrEmpty(userID))
    {
        Debug.LogWarning("Cannot save score: no user logged in!");
        return;
    }

    StartCoroutine(SaveHighScoreRoutine(score));
}

private IEnumerator SaveHighScoreRoutine(int score)
{
    var highScoreData = dbReference
        .Child("users")
        .Child(userID)
        .Child("highScore")
        .GetValueAsync();

    yield return new WaitUntil(() => highScoreData.IsCompleted);

    if (highScoreData.IsFaulted || highScoreData.IsCanceled)
    {
        Debug.LogError("Failed to retrieve existing high score.");
        yield break;
    }

    int currentHighScore = 0;

    if (highScoreData.Result.Exists)
    {
        currentHighScore = Convert.ToInt32(highScoreData.Result.Value);
    }

    if (score > currentHighScore)
    {
        var saveTask = dbReference
            .Child("users")
            .Child(userID)
            .Child("highScore")
            .SetValueAsync(score);

        yield return new WaitUntil(() => saveTask.IsCompleted);

        if (saveTask.IsFaulted || saveTask.IsCanceled)
        {
            Debug.LogError("Failed to save high score: " + saveTask.Exception);
        }
        else
        {
            Debug.Log("New high score saved: " + score);
            StartCoroutine(UpdateLeaderboard(score));
        }
    }
}

    private IEnumerator UpdateLeaderboard(int score)
    {
        string currentUserID = userID;

        // Get the player's username
        var nameData = dbReference
            .Child("users")
            .Child(currentUserID)
            .Child("name")
            .GetValueAsync();

        yield return new WaitUntil(() => nameData.IsCompleted);

        if (nameData.IsFaulted || nameData.IsCanceled)
        {
            Debug.LogError("Failed to retrieve username for leaderboard: " + nameData.Exception);
            yield break;
        }

        if (!nameData.Result.Exists)
        {
            Debug.LogWarning("No username found for leaderboard entry.");
            yield break;
        }

        string playerName = nameData.Result.Value.ToString();

        // Update this player's leaderboard entry
        var leaderboardUpdate = dbReference
            .Child("leaderboard")
            .Child(currentUserID)
            .UpdateChildrenAsync(new System.Collections.Generic.Dictionary<string, object>
            {
            { "name", playerName },
            { "highScore", score }
            });

        yield return new WaitUntil(() => leaderboardUpdate.IsCompleted);

        if (leaderboardUpdate.IsFaulted || leaderboardUpdate.IsCanceled)
        {
            Debug.LogError("Failed to update leaderboard: " + leaderboardUpdate.Exception);
        }
        else
        {
            Debug.Log("Leaderboard updated for " + playerName);
        }
    }

    public void LoadHighScore(Action<int> onCallback)
    {
    if (auth.CurrentUser == null || string.IsNullOrEmpty(userID))
    {
        Debug.LogWarning("Cannot load score: no user logged in!");
        return;
    }

    StartCoroutine(LoadHighScoreRoutine(onCallback));
    }

    private IEnumerator LoadHighScoreRoutine(Action<int> onCallback)
    {
        var highScoreData = dbReference
            .Child("users")
            .Child(userID)
            .Child("highScore")
            .GetValueAsync();

        yield return new WaitUntil(() => highScoreData.IsCompleted);

        if (highScoreData.IsFaulted || highScoreData.IsCanceled)
        {
            Debug.LogError("Failed to load high score: " + highScoreData.Exception);
            yield break;
        }

        int highScore = 0;

        if (highScoreData.Result.Exists)
        {
            highScore = Convert.ToInt32(highScoreData.Result.Value);
        }

        onCallback?.Invoke(highScore);
    }

    private IEnumerator GetLeaderboard()
    {
        var leaderboardData = dbReference
            .Child("leaderboard")
            .OrderByChild("highScore")
            .LimitToLast(5)
            .GetValueAsync();

        yield return new WaitUntil(() => leaderboardData.IsCompleted);

        if (leaderboardData.IsFaulted || leaderboardData.IsCanceled)
        {
            Debug.LogError("Failed to load leaderboard: " + leaderboardData.Exception);
            yield break;
        }

        System.Collections.Generic.List<(string name, int score)> players =
            new System.Collections.Generic.List<(string, int)>();

        foreach (DataSnapshot player in leaderboardData.Result.Children)
        {
            string playerName = player.Child("name").Value?.ToString() ?? "Unknown";
            int playerScore = 0;

            if (player.Child("highScore").Exists)
            {
                playerScore = Convert.ToInt32(player.Child("highScore").Value);
            }

            players.Add((playerName, playerScore));
        }

        // Firebase returns the highest scores last, so reverse the order.
        players.Sort((a, b) => b.score.CompareTo(a.score));

        string leaderboardText = "";

        for (int i = 0; i < players.Count; i++)
        {
            leaderboardText += $"{i + 1}. {players[i].name} - {players[i].score}\n";
        }

        if (LeaderboardEntries != null)
        {
            LeaderboardEntries.text = leaderboardText;
        }
    }
}
