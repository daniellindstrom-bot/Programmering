using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private InputActionReference controls;
    [SerializeField] private InputActionReference Jump;
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float JumpPower;


    private void Update()
    {
        Vector2 input = speed * Time.deltaTime * controls.action.ReadValue<Vector2>();
        if (Jump.action.WasPressedThisFrame())
        {
            rb.linearVelocity = new Vector3(0, JumpPower, 0);
        }
            rb.linearVelocity = transform.forward * input.y + transform.right * input.x;
    }
}
