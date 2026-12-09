using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraBehavior : MonoBehaviour
{
    // public Vector3 CamOffset = new Vector3(0f, 1.2f, -2.6f);

    // private Transform _target;
    public float sensX;
    public float sensY;
    public float xRotation;
    public float yRotation;
    public Transform orientation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // _target = GameObject.Find("Player").transform;
    }

    // void LateUpdate()
    // {
    //     this.transform.position = _target.TransformPoint(CamOffset);
    //     this.transform.LookAt(_target);
    // }
    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 45f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}

