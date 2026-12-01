using UnityEngine;
using UnityEngine.InputSystem;
public class PickupScript : MonoBehaviour
{
    [SerializeField] InputActionReference Interact;
    [SerializeField] LayerMask pickuppables;
    [SerializeField] Transform CameraTransform;
    [SerializeField] float grabDistance;
    [SerializeField] bool isPickedUp;
    [SerializeField] Transform box;


    // Update is called once per frame

    private void FixedUpdate()
    {
        if (isPickedUp)
        {
            Vector3 offset = CameraTransform.forward * grabDistance;
            box.SetPositionAndRotation(Vector3.Lerp(box.position, CameraTransform.position + offset, 0.2f), Quaternion.Lerp(box.rotation, CameraTransform.rotation, 0.2f));
        }
    }
    void Update()
    {
        
        if (Interact.action.WasPressedThisFrame())
        {
            Debug.Log("test 'E'");
            if (isPickedUp)
            {
                isPickedUp = false;
                box.GetComponent<Rigidbody>().useGravity = true;
            }
            else if (Physics.Raycast(CameraTransform.position, CameraTransform.TransformDirection(Vector3.forward), out RaycastHit hit, grabDistance, pickuppables))
            {
                Debug.Log("Picked up");
                isPickedUp = true;
                box = hit.transform;
                box.GetComponent<Rigidbody>().useGravity = false;
            }
            
        }
    }
}
