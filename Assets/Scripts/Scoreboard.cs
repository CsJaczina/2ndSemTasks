using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Scoreboard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ScoreTeamA;
    [SerializeField] private TextMeshProUGUI ScoreTeamB;

    private void FixedUpdate()
    {
        ScoreTeamA.text = GameManager.Instance.ScoreTeamA.ToString();
        ScoreTeamB.text = GameManager.Instance.ScoreTeamB.ToString();
    }


}
