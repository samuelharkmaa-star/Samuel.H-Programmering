using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camerarotation : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float rotationSpeed;
    Vector2 angles = new Vector2(0f, 0f);

    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();

        input *= rotationSpeed;

        angles.y += input.x;
        angles.x -= input.y;
        angles.x = Mathf.Clamp(angles.x, -18, 90);

        Vector3 cameraRotation = new Vector3(angles.x, angles.y, 0f);
        Vector3 playerRotation = new Vector3(0f, angles.y, 0f);

        playerTransform.rotation = Quaternion.Euler(playerRotation);
        transform.localRotation = Quaternion.Euler(cameraRotation);

        Vector3 newPosition = transform.position;
        transform.position = Vector3.Lerp(transform.position, playerTransform.position, 300 * Time.deltaTime);
       
    }
}
