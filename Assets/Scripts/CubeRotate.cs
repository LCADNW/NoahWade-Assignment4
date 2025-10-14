using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeRotate : MonoBehaviour
{
    Rigidbody rb;
    public Vector3 rotateAmount;

    void Update()
    {
        transform.Rotate(rotateAmount);




        GetComponent<Rigidbody>();
    }
}
