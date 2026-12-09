using UnityEngine;

public class Ball : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PointTeamA"))
        {
            GameManager.Instance.ChangeScore(Teams.teamA);
        }
        else if (collision.CompareTag("PointTeamB"))
        {
            GameManager.Instance.ChangeScore(Teams.teamB);
        }
    }
}
