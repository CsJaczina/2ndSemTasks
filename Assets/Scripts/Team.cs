using System;
using UnityEngine;

public class Team : MonoBehaviour
{
    [SerializeField] private Teams _teamID;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            GameManager.Instance.ChangeScore(_teamID);
            
        }
    }




}
