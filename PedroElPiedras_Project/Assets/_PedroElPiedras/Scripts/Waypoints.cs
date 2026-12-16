using UnityEngine;

public class waypoints : MonoBehaviour
{
    public Transform[] points;
    public float speed = 1.5f;
    public float rotationSpeed = 5f;

    private int currentPoint = 0;

    void Update()
    {
        if (points.Length == 0) return;

        Transform target = points[currentPoint];

        Vector3 direction = target.position - transform.position;

        Vector3 lookDirection = new Vector3(direction.x, 0f, direction.z);

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);            
            
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, target.position) < 0.3f)
        {
            currentPoint++;

            if (currentPoint >= points.Length) currentPoint = 0;
        }       
    }    
}
