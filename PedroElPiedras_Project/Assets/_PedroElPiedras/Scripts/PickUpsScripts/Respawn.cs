using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.VFX;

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
    [SerializeField] PlayerController playerController;
    bool apagado;
    Color blackColor;
    Color currentColor;
    [SerializeField] bool isLerping;
    [SerializeField] VisualEffect actEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        rend.material = baseMat;
        emColor = emissiveMat.GetColor("_EmissionColor");
        blackColor = Color.black;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //other.GetComponent<PlayerController>().respawnNum = numRespawn;
            //playerController = other.GetComponent<PlayerController>();
            if (playerController.respawnNum != numRespawn)
            {
                playerController.respawnNum = numRespawn;
            }
            
            if (apagado)
            {
                actEffect.Play();
                StartCoroutine(LerpEmissionColor());
            }

            anim.SetBool("Activate", true);
          
        }
    }
    private void Update()
    {
        if (playerController != null && playerController.respawnNum != numRespawn && !apagado)
        {
            StartCoroutine(LerpApagado());
        }

        if (isLerping) 
        {
            rend.material.SetColor("_EmissionColor", currentColor);
        }
        if (apagado)
        {
            anim.SetBool("Activate", false);
        }
    }

    IEnumerator LerpApagado()
    {
        apagado = true;

        float elapsedTime = 0f;

        while (elapsedTime < lerpTime)
        {
            float t = elapsedTime / lerpTime;
            isLerping = true;
           
            currentColor = Color.Lerp(emColor, blackColor, t);

            //rend.material.SetColor("_EmissionColor", currentColor);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        isLerping = false;
        rend.material.SetColor("_EmissionColor", blackColor);
        rend.material = baseMat;


    }


    IEnumerator LerpEmissionColor()
    {
        apagado = false;
        rend.material = emissiveMat;

        float elapsedTime = 0f;

        while (elapsedTime < lerpTime)
        {
            float t = elapsedTime / lerpTime;
            isLerping = true;
            currentColor = Color.Lerp(blackColor, emColor, t);

            //rend.material.SetColor("_EmissionColor", currentColor);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        isLerping = false;

    }

}
