using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0,5,8);

    private void FixedUpdate()
    {
        transform.position = target.position + offset;
        transform.LookAt(target);
    }
}
