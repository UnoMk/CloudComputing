using Firebase.Database;
using UnityEngine;
using TMPro;
using System.Collections;
using System;
using Firebase.Auth;

public class DatabaseManager : MonoBehaviour
{
    public TMP_Text NameText;
    public TMP_Text MoneyText;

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

        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            Debug.Log("Still logged in!");
            Debug.Log("User UID: " +
                FirebaseAuth.DefaultInstance.CurrentUser.UserId);
        }
        else
        {
            Debug.LogError("No authenticated user found!");
        }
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
    }

    public void SetUserID(string id)
    {
        userID = id;

        Debug.Log("UID assigned to DatabaseManager: " + userID);
    }

    public void ClearUserInfo()
    {
        userID = null;
        NameText.text = "Name:";
    }
}
