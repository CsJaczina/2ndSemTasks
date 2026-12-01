using UnityEngine;

public class Ball : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PointTeamA"))
        {
            GameManager.Instance.ScoreTeamA++;

            GameManager.Instance.SaveScore("teamA");

            Debug.Log(GameManager.Instance.ScoreTeamA);
        }
        else if (collision.CompareTag("PointTeamB"))
        {
            GameManager.Instance.ScoreTeamB++;

            GameManager.Instance.SaveScore("teamB");

            Debug.Log(GameManager.Instance.ScoreTeamB);
        }
    }
}
