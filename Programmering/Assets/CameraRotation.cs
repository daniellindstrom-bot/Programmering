using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotation : MonoBehaviour
{

    [SerializeField] InputActionReference controls;
    [SerializeField] private float rotationSpeed; // 0.2
    [SerializeField] private float xRotation, yRotation;
    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private Transform CameraTransform;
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

        yRotation += rotationSpeed * input.x;
        xRotation -= rotationSpeed * input.y;

       // xRotation = Mathf.Clamp(xRotation, -90, 90);
        eulerAngles.x = xRotation;
        eulerAngles.y = yRotation;

        CameraTransform.localRotation = Quaternion.Euler(new Vector3(eulerAngles.x, 0, 0));

        Vector3 newPlayerRotation = eulerAngles;
        newPlayerRotation.z = 0;
        newPlayerRotation.x = 0;

        transform.rotation = Quaternion.Euler(newPlayerRotation);
    }
}
