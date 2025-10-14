using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destruct : MonoBehaviour
{
    public GameObject timeBomb;
    public float timeToBomb = 5;


    void Update()
    {
        timeToBomb = timeToBomb - Time.deltaTime;
        if (timeToBomb <= 0 )
        {
            Destroy( timeBomb );
        }





    }

    
}
