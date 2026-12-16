using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Vidas : MonoBehaviour
{
    public float vida = 3f;
    public float maxVida = 3f;
    public float damage;
    public Image barraVida;
    public CanvasGroup deathScreen;
    public CameraAnimations cmCamera;

    public GameObject barraVidaObject;
    public GameObject costeCurarObject;
    public float damageRate = 0.5f;
    public float damageRateTime = 0f;
    public PlayerController playerController;
    private SkinnedMeshRenderer playerMesh;
    Animator anim;
    public bool isDying = false;
    [SerializeField] Rigidbody rb;
    [SerializeField] CapsuleCollider capsuleCollider;
    

    public GameObject[] healPickUps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMesh = GetComponentInChildren<SkinnedMeshRenderer>();
        anim = GetComponentInChildren<Animator>();
    }
   
     public void ResetHealPickUp()
    {
        for (int i = 0; i < healPickUps.Length; i++)
        {
            healPickUps[i].SetActive(true);
        }
    }
    public void Golpeado(float damage)
    {
        if(Time.time > damageRateTime)
        {
            if (isDying) return;
            vida -= damage;
            vida = Mathf.Clamp(vida, 0, maxVida);
            cmCamera.Shake(20f, 0.2f);
            StartCoroutine(Blink());
            ActualizarBarraVida();
            anim.SetTrigger("isDamaged");
            if (vida <= 0)
            {
                StartCoroutine(AnimacionMuerte());
                StartCoroutine(DelayVida());
                ResetHealPickUp();
            }
            damageRateTime = Time.time + damageRate;
        }
        
    }

    public void Curar(float cura)
    {
        if (vida < maxVida && playerController.Energia>=3)
        {
            vida += cura;
            ActualizarBarraVida();
            playerController.Energia -= 3;
            playerController.EnergiaUIGestion();
            StartCoroutine(QuitarCosteCura());
        }
        if(vida == maxVida)
        {
            vida = maxVida;
            ActualizarBarraVida();
        }
    }

    public void ActualizarBarraVida()
    {
        barraVidaObject.SetActive(true);
        barraVida.fillAmount = vida / maxVida;
        StartCoroutine(QuitarBarraVida());
    }
    IEnumerator DelayVida()
    {
        yield return new WaitForSeconds(0.01f);
        vida = maxVida;
        ActualizarBarraVida();

    }

    IEnumerator AnimacionMuerte()
    {
        isDying = true;

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;
        capsuleCollider.enabled = false;
        
        anim.SetTrigger("isDead");
        StartCoroutine(cmCamera.Zoom(35f, 1f));
        yield return StartCoroutine(cmCamera.CameraOffset(new Vector3(0f, -2f, 0f), 1f));
        yield return null;

        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("AM_Death"));
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.8f);
        
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(FadeScreen(0f, 1f, 1f));
        transform.position = playerController.respawn[playerController.respawnNum].position;
        yield return StartCoroutine(cmCamera.ResetCamera());
        yield return StartCoroutine(cmCamera.CameraOffset(cmCamera.GetOriginalOffset(), 1f));
        anim.SetTrigger("isIdle");
        yield return StartCoroutine(FadeScreen(1f, 0f, 1f));

        rb.gameObject.SetActive(true);
        rb.isKinematic = false;
        rb.useGravity = true;
        capsuleCollider.enabled = true;
        isDying = false;
    }
    
    IEnumerator Blink()
    {
        for (int i = 0; i < 6; i++)
        {
            playerMesh.enabled = !playerMesh.enabled;
            yield return new WaitForSeconds(0.15f);
        }

        playerMesh.enabled = true;
    }

    IEnumerator FadeScreen(float start, float end, float duration)
    {
        float elapsed = 0f;

        deathScreen.alpha = start;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            deathScreen.alpha = Mathf.Lerp(start, end, elapsed / duration);

            yield return null;
        }

        deathScreen.alpha = end;
    }

    public void FadeScreenGestion()
    {
        StartCoroutine(FadeCamera());
    }
    IEnumerator FadeCamera()
    {
        yield return StartCoroutine(FadeScreen(0f, 1f, 0.2f));
        yield return new WaitForSeconds(0.2f);
        yield return StartCoroutine(FadeScreen(1f, 0f, 1f));
    }
    public void BarraVidaUIGestion()
    {
        barraVidaObject.SetActive(true);
        StartCoroutine(QuitarBarraVida());
    }
    IEnumerator QuitarBarraVida()
    {
        yield return new WaitForSeconds(2);
        barraVidaObject.SetActive(false);
    }

    IEnumerator QuitarCosteCura()
    {
        costeCurarObject.SetActive(true);
        yield return new WaitForSeconds(2);
        costeCurarObject.SetActive(false);
    }
}
