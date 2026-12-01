using UnityEngine;

public class Button : MonoBehaviour
{
    // Update is called once per frame
    [SerializeField] LayerMask pickuppables, player;
    [SerializeField] Transform door;
    void Update()
    {
        if (Physics.Raycast(transform.position, Vector3.up, 0.2f, pickuppables) || Physics.Raycast(transform.position, Vector3.up, 0.2f, player))
        {
            Debug.Log("Opened Door");
            Vector3 EulerAngles = new Vector3(door.eulerAngles.x, 90f, door.eulerAngles.z);
            door.eulerAngles = Vector3.Lerp(door.eulerAngles, EulerAngles, 0.2f);
        }
        else door.eulerAngles = Vector3.Lerp(door.eulerAngles, new Vector3(door.eulerAngles.x, 0f, door.eulerAngles.z), 0.2f);
    }
}
