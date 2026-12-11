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
    }


    public void SetUserID(string id)
    {
        userID = id;

        Debug.Log("UID assigned to DatabaseManager: " + userID);
    }

    public void SetMenuTextReferences(TMP_Text nameText, TMP_Text highScoreText)
    {
        NameText = nameText;
        HighScoreText = highScoreText;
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
        }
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
}
