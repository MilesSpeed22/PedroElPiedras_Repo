using UnityEngine;

public class SlopeRotation : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float slopeRotationSpeed = 10f;
    [SerializeField] private float rayDistance = 1.5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float sphereRadius = 0.2f;
    public bool canRotate;
    private Vector3 groundNormal;
    private Quaternion initialRotation;

    private void Start()
    {
        initialRotation = transform.localRotation;
        canRotate = true;
    }
    void Update()
    {
        RotateOnSlope();
    }

    void RotateOnSlope()
    {
        if (canRotate)
        {
            Vector3 origin = player.position + Vector3.up * 0.5f;

            if (Physics.SphereCast(origin, sphereRadius, Vector3.down, out RaycastHit hit, rayDistance, groundLayer))
            {
                Vector3 localNormal = player.InverseTransformDirection(hit.normal);

                Quaternion targetRotation = Quaternion.FromToRotation(initialRotation * Vector3.up, localNormal) * initialRotation;

                float smooth = 1f - Mathf.Exp(-slopeRotationSpeed * Time.deltaTime);

                transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smooth);
            }
            else
            {
                float smooth = 1f - Mathf.Exp(-slopeRotationSpeed * Time.deltaTime);

                transform.localRotation = Quaternion.Slerp(transform.localRotation, initialRotation, smooth);
            }
        }
       
    }
}
