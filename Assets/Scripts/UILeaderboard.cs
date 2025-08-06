using System;
using System.Collections;
using System.Collections.Generic;
using SimpleJSON;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class UILeaderboard : MonoBehaviour
{
    List<JSONNode> Player = new List<JSONNode>(); //please work
    [SerializeField] private TextMeshProUGUI Leaderboard;
    private JSONNode[] leaderBoardPlayers;
    private string UILeaderboardContent;
    public bool check = true;
    


    private void Update()
    {
        if (check && Leaderboard.IsActive())
        {
             check = false;
        }
    }

    private void OnEnable()
    {
        DatabaseManager.OnDataFetchComplete += OnDataFetchComplete;
    }
    
    private void OnDisable()
    {
        DatabaseManager.OnDataFetchComplete -= OnDataFetchComplete;
    }
    
    public void OnDataFetchComplete(string path, JSONNode data)
    {

        if (path != "player")
            return;
        foreach (JSONNode User in data)
        {
            Player.Add(User);
        }
        
        Debug.Log(Player[0]);
        ChristIsRealIHope();
    }
    
    public void ChristIsRealIHope()// Mr henk, I wanted to change the method name to something more professional but this current name is too suitable so i left it xD
    {
        leaderBoardPlayers = Player.ToArray();
        for (int i = 0; i < leaderBoardPlayers.Length-1; i++) // This is a sort thingy for compariosn for top 10
        {
            for (int j = 0; j < leaderBoardPlayers.Length-1; j++)
            {
                if (leaderBoardPlayers[j]["score"] < leaderBoardPlayers[j + 1]["score"])
                {
                    JSONNode endingItAll = leaderBoardPlayers[j];
                    leaderBoardPlayers[j] = leaderBoardPlayers[j + 1];
                    leaderBoardPlayers[j + 1] = endingItAll;

                }
            }
        }
        
        Debug.Log(leaderBoardPlayers[0]); //it worrrkkkksss whooooo
        for (int i = 0; i < 10; i++)
        {
            UILeaderboardContent += leaderBoardPlayers[i]["name"] + " : " + leaderBoardPlayers[i]["score"] + "\n";
        }
        Leaderboard.text = UILeaderboardContent;
    }
    
}
