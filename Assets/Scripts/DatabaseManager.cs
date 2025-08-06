using System;
using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

public class DatabaseManager : MonoBehaviour
{
    public delegate void DataFetchCompleteAction(string path, JSONNode data);
    public static event DataFetchCompleteAction OnDataFetchComplete;
    [SerializeField] private string baseUrl;
    public static DatabaseManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }
    
    public void addUser(UserObject userObject)
    {
        byte[] body = System.Text.Encoding.UTF8.GetBytes(
            JsonUtility.ToJson(userObject) //C# Object, body is the actual data we are sending
            ); //The data we are sending, makes sure it's in json format.
        StartCoroutine(PostUserData("player",body));
    }
    private IEnumerator PostUserData(string path, byte[] body)
    {   
        //creating the URL path to post the data into
        string URL = baseUrl + path + ".json"; 
        //trying to establish a link to the web
        UnityWebRequest www = new UnityWebRequest(URL, "POST");
        //The Request
        www.uploadHandler = new UploadHandlerRaw(body); //Is used to upload data, class in unity
        //The Response
        www.downloadHandler = new DownloadHandlerBuffer(); //Is used to download data, class in unity
        www.SetRequestHeader("Content-Type","application/json");
        yield return www.SendWebRequest();
        if (www.result == UnityWebRequest.Result.ConnectionError ||
            www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error); //failed to send and logs the error
        }
        else
        {
            Debug.Log("Object added to database");
            Debug.Log(www.downloadHandler.text);
        }
    }

    private IEnumerator FetchData(string path)
    {
        string URL = baseUrl + path + ".json";
        UnityWebRequest www = UnityWebRequest.Get(URL);

        yield return www.SendWebRequest();
        
        if (www.result == UnityWebRequest.Result.ConnectionError ||
            www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.Log(www.error); //failed to send and logs the error
        }
        else
        {
            OnDataFetchComplete?.Invoke(path, JSON.Parse(www.downloadHandler.text));
        }
    }
    
    public void GetData(string path)
    {
        StartCoroutine(FetchData(path));
    }
    
}