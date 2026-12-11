using UnityEngine;

public class PisarPlataforma : MonoBehaviour
{
    public SlopeRotation slopeRotation;
    private void Start()
    {
        slopeRotation = new SlopeRotation();
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(transform);
            slopeRotation.canRotate = false;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.SetParent(null);
            slopeRotation.canRotate = true;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
            slopeRotation.canRotate = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
            slopeRotation.canRotate = true;
        }
    }
}
