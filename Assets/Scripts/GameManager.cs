using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<Teams, int> OnScore;

    public int ScoreTeamA { get; private set; }
    public int ScoreTeamB { get; private set; }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey("scoreTeamA") && PlayerPrefs.HasKey("scoreTeamB"))
        {
            LoadScore();
        }
        else
        {
            PlayerPrefs.SetInt("scoreTeamA", 0);
            PlayerPrefs.SetInt("scoreTeamB", 0);

            LoadScore();
        }

        //Debug.Log(ScoreTeamA);
    }


    private void LoadScore()
    {
        ScoreTeamA = PlayerPrefs.GetInt("scoreTeamA");
        ScoreTeamB = PlayerPrefs.GetInt("scoreTeamB");
    }

    public void SaveScore(string team)
    {
        if (team == "teamA")
        {
            PlayerPrefs.SetInt("scoreTeamA", ScoreTeamA);
        }
        else if (team == "teamB")
        {
            PlayerPrefs.SetInt("scoreTeamB", ScoreTeamB);
        }

    }
    public void ChangeScore(Teams teams)
    {
        int score = 0;

        if (teams == Teams.teamA)
        {
            ScoreTeamA++;
            score = ScoreTeamA;
            SaveScore("teamA");
        }
        else if (teams == Teams.teamB)
        {
            ScoreTeamB++;
            score = ScoreTeamB;
            SaveScore("teamB");
        }

        OnScore?.Invoke(teams, score);
    }

    public void ResetScore()
    {
        ScoreTeamA = 0;
        SaveScore("teamA");

        ScoreTeamB = 0;
        SaveScore("teamB");
    }

}
