using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Scoreboard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ScoreTeamA;
    [SerializeField] private TextMeshProUGUI ScoreTeamB;


    private void Start()
    {
        GameManager.Instance.OnScore += UpdateScore;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnScore -= UpdateScore;
    }

    //private void FixedUpdate()
    //{
    //    ScoreTeamA.text = GameManager.Instance.ScoreTeamA.ToString();
    //    ScoreTeamB.text = GameManager.Instance.ScoreTeamB.ToString();
    //}


    private void UpdateScore(Teams teamID, int score) 
    {
        if (teamID == Teams.teamA)
        {
            ScoreTeamA.text = score.ToString();
        }
        else if (teamID == Teams.teamB)
        {
            ScoreTeamB.text = score.ToString();
        }
    }


}
