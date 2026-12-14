using UnityEngine;
using UnityEngine.InputSystem;
public class P1_Doorinteraction : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private GameObject objekt;

    // Update is called once per frame
    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
       if( input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 3f, mask))
        {
            Destroy(hit.transform.gameObject);
            
            Debug.Log("Träff");
        }
    }
}
