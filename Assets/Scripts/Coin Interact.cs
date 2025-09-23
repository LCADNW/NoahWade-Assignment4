 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CoinInteract : MonoBehaviour
{
    public bool isPlayer;
    public bool isTrapped;
    public GameObject player;
    public int coinScore = 0;
    public PlayerMovement2 playerMovement2;
    //  public TMP_Text scoreText;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            coinScore += 10;
            Destroy(gameObject);
            Debug.Log("added score!");

        }
        else
        {
            player.gameObject.GetComponent<PlayerMovement2>().playerHealth -= 50;


            Debug.Log("no points!");
            Destroy(gameObject);

        }
        if (player.gameObject.GetComponent<PlayerMovement2>().playerHealth <= 0)
        {

            Debug.Log("you died haha!");
        }
        else
        {
        }
    }
}













