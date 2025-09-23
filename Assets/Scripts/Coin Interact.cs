 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script : MonoBehaviour
{
    public bool isTrapped;
    public GameObject player;
    public int coinScore = 0;

    public void OnTriggerEnter(Collider other)
    {
        if (isTrapped == true)
        {
            other.gameObject.GetComponent<PlayerMovement>().playerHealth -= 50;
            

        }
        else
        {
            coinScore += 10;
        }


        Debug.Log("touched coin");
        Destroy(gameObject);
    }

    void PlayerDeath()
    {

        if (player.gameObject.GetComponent<PlayerMovement>().playerHealth <= 0)
        {
           
            Debug.Log("you died haha");






        }

    }
}



   


