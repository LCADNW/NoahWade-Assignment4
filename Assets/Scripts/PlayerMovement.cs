using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    public float playerSpeed = 10f;
    public float moveX;
    public float moveY;
    public float moveZ;
    public int playerHealth = 100;
    private Rigidbody rb;

    private void Start()
    {
       rb = GetComponent<Rigidbody>();
    }
    // Update is called once per frame
    void Update()
    {
        moveX = Input.GetAxis("Horizontal");
        moveY = Input.GetAxis("Vertical");
        
    }
    private void FixedUpdate()
    {
        Vector3 moveVector = new Vector3(moveX, 0 , moveY);
        rb.AddForce(moveVector, ForceMode.Impulse);
    }



}
