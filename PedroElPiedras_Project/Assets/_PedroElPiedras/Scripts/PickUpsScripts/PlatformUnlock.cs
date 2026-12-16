using System.Collections;
using TMPro;
using UnityEngine;

public class PlatformUnlock : MonoBehaviour
{
    public GameObject bolaDesactivar;
    public GameObject bolaActivar;
    public TextMeshProUGUI contadorPlataforma;
    public GameObject contador;
    PlayerController playerController;
    public GameObject Portal;

    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerController = other.GetComponent<PlayerController>();
            if (playerController.Estrellas >= 6)
            {
                other.GetComponent<PlayerController>().platformUnlock = true;

                bolaDesactivar.SetActive(false);
                bolaActivar.SetActive(true);
                Destroy(gameObject);
            }
            else
            {
                contadorPlataforma.text = playerController.Estrellas + " / 6";
                contador.SetActive(true);
                StartCoroutine(ContadorCC());
                Portal.SetActive(true);
            }
            
        }

        IEnumerator ContadorCC()
        {
            yield return new WaitForSeconds(5);
            contador.SetActive(false);
        }
    }
}
