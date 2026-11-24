using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class CameraContoller : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private Transform Player;

    [SerializeField] private float cameraSpeed;
    [SerializeField] private float xRotation = 0f;
    [SerializeField] private float yRotation = 0f;


    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        xRotation = Mathf.Clamp(xRotation += input.y, -10, 60);
        yRotation += input.x;
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        eulerAngles.y = yRotation;
        eulerAngles.x = xRotation;
        transform.rotation = Quaternion.Euler(eulerAngles);

        Vector3 playerRotation = eulerAngles;
    }
}
