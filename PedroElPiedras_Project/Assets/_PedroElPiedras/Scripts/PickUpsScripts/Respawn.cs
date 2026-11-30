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
        emColor = emissiveMat.color;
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
            
            StartCoroutine(LerpEmissionColor());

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

        float elapsedTime = 0f;

        while (elapsedTime < lerpTime)
        {
            float t = elapsedTime / lerpTime;

            Color currentColor = Color.Lerp(emColor, blackColor, t);

            rend.material.SetColor("_EmissionColor", currentColor);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        rend.material.SetColor("_EmissionColor", blackColor);
        rend.material = baseMat;

    }


    IEnumerator LerpEmissionColor()
    {
        rend.material = emissiveMat;

        float elapsedTime = 0f;

        while (elapsedTime < lerpTime)
        {
            float t = elapsedTime / lerpTime;

            Color currentColor = Color.Lerp(blackColor, emColor, t);

            rend.material.SetColor("_EmissionColor", emColor);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

    }

}
