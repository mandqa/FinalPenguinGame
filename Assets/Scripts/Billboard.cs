using UnityEngine;

public class Billboard : MonoBehaviour
{
    //how quick sprite rotates towards camera
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float rotationAmount = 0.35f;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        // finds the direction toward the camera
        Vector3 direction = mainCamera.transform.position - transform.position;

        // keep rotation on the y axis only, ignores camera height difference
        direction.y = 0;

        if (direction.sqrMagnitude < 0.001f) return;
        
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        //blends current rotation with camera face rotation, prevents sprite from turning towards camera compeltely
        targetRotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationAmount
        );

        //smoothly rotates sprite toward the partially rotation
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}