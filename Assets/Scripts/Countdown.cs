using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Countdown : MonoBehaviour
{
    public float realTime = 10;
    void Update()
    {
        realTime = realTime - Time.deltaTime;
        Debug.Log("0" + realTime);

        if (realTime <= 0) 
        {
            Debug.Log("Time's Up!");
        }

        }
}
