using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine;

public class APISystem : MonoBehaviour
{
    const string URI = "tenenet.net/api";
    const string token = "cbb38fbc375f1fad7b20b52f8633ac4c"; // Your API token
    const string leaderboard_id = "scoreboeard_1"; // Leaderboard ID

    public ContainerA containerA; // User details
    public ContainerB containerB; // Leaderboard details

    // Get leaderboard data
    public void GetLeaderboard()
    {
        StartCoroutine(GetLeaderboardController());
    }

    // Get player data by alias
    public void GetPlayer(string alias)
    {
        StartCoroutine(GetPlayerController(alias));
    }

    // Register a new player
    public void Register(string alias, string id, string fname, string lname)
    {
        StartCoroutine(UploadController(alias, id, fname, lname));
    }

    // Insert player activity data (e.g., score)
    public void InsertPlayerActivity(string alias, string metric_ID, string addOrRemove, string value)
    {
        StartCoroutine(InsertPlayerActivityController(alias, metric_ID, addOrRemove, value));
    }

    // Enable a player in the system
    public void EnablePlayer(string alias)
    {
        StartCoroutine(EnablePlayerController(alias));
    }

    // Disable a player in the system
    public void DisablePlayer(string alias)
    {
        StartCoroutine(DisablePlayerController(alias));
    }

    // Register a new player by sending a POST request
    public IEnumerator UploadController(string alias, string id, string fname, string lname)
    {
        // Prepare the data to send via POST
        WWWForm form = new WWWForm();
        form.AddField("token", token);  // Add the token
        form.AddField("alias", alias);  // Add the alias
        form.AddField("id", id);        // Add the ID
        form.AddField("fname", fname);  // Add the first name
        form.AddField("lname", lname);  // Add the last name

        // Create the POST request
        UnityWebRequest www = UnityWebRequest.Post(URI + "/createPlayer", form);

        // Send the request and wait for the response
        yield return www.SendWebRequest();

        // Check if the request resulted in an error
        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);  // Log the error if any
        }
        else
        {
            // Enable player if registration is successful
            EnablePlayer(alias);
            Debug.Log(www.downloadHandler.text);  // Log the response from the API
        }
    }

    // Enable a player via a POST request
    public IEnumerator EnablePlayerController(string alias)
    {
        WWWForm form = new WWWForm();
        form.AddField("token", token);
        form.AddField("alias", alias);

        UnityWebRequest www = UnityWebRequest.Post(URI + "/enablePlayer", form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log(www.downloadHandler.text);
        }
    }

    // Disable a player via a POST request
    public IEnumerator DisablePlayerController(string alias)
    {
        WWWForm form = new WWWForm();
        form.AddField("token", token);
        form.AddField("alias", alias);

        UnityWebRequest www = UnityWebRequest.Post(URI + "/disablePlayer", form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);
        }
        else
        {
            Debug.Log(www.downloadHandler.text);
        }
    }

    // Get player data by alias via a POST request
    public IEnumerator GetPlayerController(string alias)
    {
        Debug.Log("Getting player's data...");
        WWWForm form = new WWWForm();
        form.AddField("token", token);
        form.AddField("alias", alias);

        UnityWebRequest www = UnityWebRequest.Post(URI + "/getPlayer", form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);
            StartCoroutine(GetPlayerController(alias));  // Retry on failure
        }
        else
        {
            Debug.Log(www.downloadHandler.text);
            containerA = JsonUtility.FromJson<ContainerA>(www.downloadHandler.text);  // Deserialize response
        }
    }

    // Insert player activity data (e.g., score) via a POST request
    public IEnumerator InsertPlayerActivityController(string alias, string valueToChange, string addOrRemove, string value)
    {
        Debug.Log("Inserting player's activity data...");

        // Prepare the data for the POST request
        WWWForm form = new WWWForm();
        form.AddField("token", token);
        form.AddField("alias", alias);
        form.AddField("id", valueToChange);
        form.AddField("operator", addOrRemove);
        form.AddField("value", value);

        UnityWebRequest www = UnityWebRequest.Post(URI + "/insertPlayerActivity", form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);
            StartCoroutine(InsertPlayerActivityController(alias, valueToChange, addOrRemove, value));  // Retry on failure
        }
        else
        {
            Debug.Log("Complete inserting player's activity data!");
            Debug.Log(www.downloadHandler.text);
        }
    }

    // Get leaderboard data via a POST request
    private IEnumerator GetLeaderboardController()
    {
        Debug.Log("Getting shooting leaderboard...");

        // Prepare the data for the POST request
        WWWForm form = new WWWForm();
        form.AddField("token", token);
        form.AddField("id", leaderboard_id);

        UnityWebRequest www = UnityWebRequest.Post(URI + "/getLeaderboard", form);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error);
            StartCoroutine(GetLeaderboardController());  // Retry on failure
        }
        else
        {
            Debug.Log("Complete getting shooting leaderboard!");
            Debug.Log(www.downloadHandler.text);
            containerB = JsonUtility.FromJson<ContainerB>(www.downloadHandler.text);  // Deserialize leaderboard response
        }
    }
}
