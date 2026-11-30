using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class Respawn : MonoBehaviour
{
    //public GameObject refRespawn;
    [SerializeField] int numRespawn;
    [SerializeField] Renderer rend;
    [SerializeField] float lerpTime = 1.5f;
    [SerializeField] Material emissiveMat;
    [SerializeField] Material baseMat;
    Color emColor;
    public Animator anim;
    PlayerController playerController;
    bool apagado;
    Color blackColor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnAwake()
    {
        rend.material = baseMat;
        emColor = new Color(191f / 255f, 168f / 255f, 66f / 255f, 1f);
        anim = GetComponent<Animator>();
        blackColor = Color.black;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //other.GetComponent<PlayerController>().respawnNum = numRespawn;
            playerController = other.GetComponent<PlayerController>();
            playerController.respawnNum = numRespawn;
            
            LerpEmissionColor();

            anim.SetBool("Activate", true);
        }
    }
    private void Update()
    {
        if (playerController.respawnNum != numRespawn && !apagado)
        {
            StartCoroutine(LerpApagado());
        }
    }

    IEnumerator LerpApagado()
    {
        apagado = true;
        rend.material.SetColor("_EmissionColor", Color.Lerp(emColor, blackColor, lerpTime));
        yield return new WaitForSeconds(lerpTime);
        rend.material = baseMat;

    }

    private void LerpEmissionColor()
    {
        rend.material = emissiveMat;



        rend.material.SetColor("_EmissionColor", blackColor);
        Debug.Log("Negros");
        rend.material.SetColor("_EmissionColor", Color.Lerp(blackColor, emColor,lerpTime));
        apagado = false;
    }
}
