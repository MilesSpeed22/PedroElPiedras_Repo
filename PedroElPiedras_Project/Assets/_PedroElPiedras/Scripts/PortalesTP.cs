using UnityEngine;

public class PortalesTP : MonoBehaviour
{
    public Transform TPPoss;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.position = TPPoss.position;
            gameObject.SetActive(false);
        }
    }

}
