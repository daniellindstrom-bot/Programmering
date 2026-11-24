using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody rb;


    private void Update()
    {
        Vector2 input = speed * Time.deltaTime * controls.action.ReadValue<Vector2>();
        transform.Translate(new Vector3(input.x, 0, input.y), Space.Self);
    }
}
