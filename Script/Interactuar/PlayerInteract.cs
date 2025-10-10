using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    RaycastHit hit;
    [SerializeField] float raycastDistance;
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * raycastDistance, Color.red);
        if (Physics.Raycast(transform.position, transform.forward, out hit, raycastDistance))
        {
            InteractClass interactuar = hit.collider.GetComponent<InteractClass>();
            if (interactuar != null && Input.GetKeyUp(KeyCode.E))
            {
                interactuar.Interactuar();
            
            }
        }
    }
}
