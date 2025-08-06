using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreSubmission : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TextMeshProUGUI factInputField;
    [SerializeField] private Button submitButton;
    [SerializeField] private GameObject leaderBoard;
     private UILeaderboard death;

    public void Start()
    {
        submitButton.onClick.AddListener(SubmitForm);
        death = leaderBoard.GetComponent<UILeaderboard>();
    }

    private void SubmitForm()
    {
        submitButton.interactable = false;
        UserObject user = new UserObject()
        {
            name = nameInputField.text,
            score = int.Parse(factInputField.text)
        };
        DatabaseManager.Instance.addUser(user);
        DatabaseManager.Instance.GetData("player");
       // death.check = true;
    }
}
