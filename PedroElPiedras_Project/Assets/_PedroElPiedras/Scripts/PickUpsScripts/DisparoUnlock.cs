using System.Collections;
using TMPro;
using UnityEngine;

public class DisparoUnlock : MonoBehaviour
{
    public Transform lockSpawn;
    public TextMeshProUGUI contadorPlataforma;
    public GameObject contador;
    PlayerController playerController;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.GetComponent<PlayerController>().Estrellas >= 12)
            {
                other.GetComponent<PlayerController>().disparoUnlock = true;
                other.GetComponent<PlayerController>().bulletPossObject.SetActive(true);
                Destroy(gameObject);
            }
            else
            {
                playerController = other.GetComponent<PlayerController>();
                contadorPlataforma.text = playerController.Estrellas + " / 12";
                contador.SetActive(true);
                StartCoroutine(ContadorCC());
                other.transform.position = lockSpawn.position;
            }
        }
    }

    IEnumerator ContadorCC()
    {
        yield return new WaitForSeconds(5);
        contador.SetActive(false);
        
    }
}
