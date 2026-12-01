using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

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

    public int ScoreTeamA;

    public int ScoreTeamB;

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

}
