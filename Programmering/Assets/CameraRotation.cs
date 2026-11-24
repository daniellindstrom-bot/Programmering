using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotation : MonoBehaviour
{

    [SerializeField] InputActionReference controls;
    [SerializeField] private float rotationSpeed; // 0.2
    [SerializeField] private float xRotation;
    [SerializeField] private Transform PlayerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        Debug.Log(input);
       Vector3 eulerAngles = transform.eulerAngles;

        eulerAngles.y += rotationSpeed * input.x;
        xRotation -= rotationSpeed * input.y;

        xRotation = Mathf.Clamp(xRotation, -90, 90);
        eulerAngles.x = xRotation;

        transform.rotation = Quaternion.Euler(eulerAngles);

        Vector3 newPlayerRotation = transform.rotation.eulerAngles;
        newPlayerRotation.x = 0;
        newPlayerRotation.z = 0;

        PlayerTransform.rotation = Quaternion.Euler(newPlayerRotation);
    }
}
