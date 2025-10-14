using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerSLow : MonoBehaviour
{
    public float speed = 5f;
    public Transform player;
    Vector3 playerPosition;
    void Start()
    {
        playerPosition = player.transform.position;
    }

    private void Update()
    {
        MoveToPlayer();
            IfHit();
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, (speed * Time.deltaTime));    
    }
    void IfHit()
    {
        if (playerPosition == transform.position)
        {
            Destroy(gameObject);
        }

    }

}




