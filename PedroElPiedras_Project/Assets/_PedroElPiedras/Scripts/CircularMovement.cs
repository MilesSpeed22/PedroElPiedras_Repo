using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    public Transform center;
    public float radius = 5f;
    public float speed = 1f;
    private float angle = 0f;

    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        transform.position = center.position + new Vector3(x, 0f, z);

        Vector3 direction = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle));

        transform.rotation = Quaternion.LookRotation(direction);
    }
}
