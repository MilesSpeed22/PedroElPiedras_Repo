using TMPro;
using UnityEngine;

public class EnergiaPickUp : MonoBehaviour
{
    [SerializeField] private float numEnergia;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().Energia += numEnergia;
            other.GetComponent<PlayerController>().EnergiaUIGestion();
            other.GetComponent<PlayerController>().textEnergia.text = other.GetComponent<PlayerController>().Energia + "";
            Destroy(gameObject);
        }
    }
}
