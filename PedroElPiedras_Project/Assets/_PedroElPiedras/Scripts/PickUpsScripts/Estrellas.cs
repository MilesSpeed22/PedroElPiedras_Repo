using UnityEngine;

public class Estrellas : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Estrellas++;
            other.GetComponent<PlayerController>().EstrellasUIGestion();
            Destroy(gameObject);
        }
    }
}
