using UnityEngine;

public class GoToPlayer : MonoBehaviour
{

    [SerializeField] private Transform Player;
    [SerializeField] private float trackingSpeed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, Player.position, trackingSpeed * Time.deltaTime);

    }
}
