using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PortalTemplo : MonoBehaviour
{
    
    public Transform poss2;
    [SerializeField] private int numScene;

    public TextMeshProUGUI contadorPlataforma;
    public GameObject contador;
    PlayerController playerController;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.GetComponent<PlayerController>().Estrellas >= 18)
            {
                SceneManager.LoadScene(numScene);
            }
            else
            {
                collision.gameObject.transform.position = poss2.position;
                playerController = collision.collider.GetComponent<PlayerController>();
                contadorPlataforma.text = playerController.Estrellas + " / 18";
                contador.SetActive(true);
                StartCoroutine(ContadorCC());
            }
        }
    }
    IEnumerator ContadorCC()
    {
        yield return new WaitForSeconds(5);
        contador.SetActive(false);

    }
}
