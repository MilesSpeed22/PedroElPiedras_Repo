using UnityEngine;

public class PortalTemplo : MonoBehaviour
{
    public Transform poss1;
    public Transform poss2;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.GetComponent<PlayerController>().Estrellas >= 12)
            {
                collision.gameObject.transform.position = poss1.position;
            }
            else
            {
                collision.gameObject.transform.position = poss2.position;
            }
        }
    }
}
