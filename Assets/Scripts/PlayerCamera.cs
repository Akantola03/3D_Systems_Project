using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform playerBody;

    public float sensitivity = 200f;
    public float movementMultiplier = 10f;
    float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        playerBody = transform.parent;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        xRotation -= mouseY * movementMultiplier;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX * movementMultiplier);


        // Movement
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            playerBody.position += forward * 5f *Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();

            playerBody.position -= forward * 5f *Time.deltaTime;
        }
    }
}
