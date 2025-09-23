 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class CoinInteract : MonoBehaviour
{
    public bool isPlayer;
    public bool isTrapped;
    public GameObject player;
    public int coinValue = 10;
    public PlayerMovement2 playerMovement2;
    //  public TMP_Text scoreText;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            coinValue += 10;
            Destroy(gameObject);
            Debug.Log("added score!");

        }
        else
        {
            player.gameObject.GetComponent<PlayerMovement2>().playerHealth -= 20;


            Debug.Log("no points!");
            Destroy(gameObject);

        }
        if (player.gameObject.GetComponent<PlayerMovement2>().playerHealth <= 0)
        {
            SceneManager.LoadScene("RestartScene");
            Debug.Log("you died haha!");
        }
        else
        {
            
        }
    }
}
