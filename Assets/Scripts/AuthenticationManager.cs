using Firebase;
using Firebase.Auth;
using Firebase.Database;
using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class AuthenticationManager : MonoBehaviour
{
    private FirebaseAuth auth;
    private DatabaseReference dbReference;

    public TMP_InputField Name;
    public TMP_InputField Email;
    public TMP_InputField Passcode;

    public TMP_Text NameText;
    public TMP_Text HighScoreText;

    async void Start()
    {
        var dependencyStatus =
            await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            auth = FirebaseAuth.DefaultInstance;
            Debug.Log("Firebase Authentication ready!");
        }
        else
        {
            Debug.LogError("Firebase dependencies not available: "
                + dependencyStatus);
        }

        dbReference = FirebaseDatabase.GetInstance(
        "https://advanced-technology-5452a-default-rtdb.europe-west1.firebasedatabase.app/"
        ).RootReference;
    }

    public async void Register()
    {
        string username = Name.text;
        string email = Email.text;
        string password = Passcode.text;

        // Check fields aren't empty
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            Debug.LogError("Please fill in all fields!");
            return;
        }

        if (password.Length < 6)
        {
            Debug.LogError("Password must be at least 6 characters!");
            return;
        }

        try
        {
            // Create Firebase Authentication account
            AuthResult result =
                await auth.CreateUserWithEmailAndPasswordAsync(
                    email, password);

            // Get the account's unique Firebase ID
            string userID = result.User.UserId;

            // Save username in Realtime Database
            await dbReference.Child("users")
                .Child(userID)
                .Child("name")
                .SetValueAsync(username);

            Debug.Log("Account created successfully!");
            Debug.Log("User ID: " + userID);
        }
        catch (Exception e)
        {
            Debug.LogError("Registration failed: " + e.Message);
        }
    }

    public async void Register(string email, string password)
    {
        try
        {
            AuthResult result =
                await auth.CreateUserWithEmailAndPasswordAsync(
                    email, password);

            Debug.Log("Account created! UID: " +
                result.User.UserId);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Registration failed: " + e.Message);
        }
    }

    public async void Login()
    {
        string email = Email.text;
        string password = Passcode.text;

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            Debug.LogError("Enter your email and password!");
            return;
        }

        try
        {
            AuthResult result =
                await auth.SignInWithEmailAndPasswordAsync(
                    email, password);

            Debug.Log("Login successful!");
            Debug.Log("User ID: " + result.User.UserId);

            DatabaseManager databaseManager =
                FindFirstObjectByType<DatabaseManager>();

            if (databaseManager != null)
            {
                databaseManager.SetMenuTextReferences(NameText, HighScoreText);
                databaseManager.SetUserID(result.User.UserId);
                databaseManager.GetUserInfo();
            }
            else
            {
                Debug.LogError("DatabaseManager not found!");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Login failed: " + e.Message);
        }
    }

    public async void Login(string email, string password)
    {
        try
        {
            AuthResult result =
                await auth.SignInWithEmailAndPasswordAsync(
                    email, password);

            Debug.Log("Login successful! UID: " +
                result.User.UserId);

            DatabaseManager databaseManager =
            FindFirstObjectByType<DatabaseManager>();

            if (databaseManager != null)
            {
                databaseManager.SetMenuTextReferences(NameText, HighScoreText);
                databaseManager.SetUserID(result.User.UserId);
                databaseManager.GetUserInfo();
                Debug.Log("UID passed to DatabaseManager!");
            }
            else
            {
                Debug.LogError("DatabaseManager not found!");
            }
        }

        catch (System.Exception e)
        {
            Debug.LogError("Login failed: " + e.Message);
        }
    }

    public void Logout()
    {
        DatabaseManager databaseManager =
            FindFirstObjectByType<DatabaseManager>();

        if (databaseManager != null)
        {
            databaseManager.SetMenuTextReferences(NameText, HighScoreText);
        }

        auth.SignOut();

        if (databaseManager != null)
        {
            databaseManager.ClearUserInfo();
        }

        Debug.Log("User signed out.");
    }
}