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

    public GameObject barraVidaObject;
    public GameObject costeCurarObject;
    public float damageRate = 0.5f;
    public float damageRateTime = 0f;
    public PlayerController playerController;
    private SkinnedMeshRenderer playerMesh;
    Animator anim;
    public bool isDying = false;
    [SerializeField] Rigidbody rb;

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
        if (vida < maxVida)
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

        anim.SetTrigger("isDead");
        yield return null;

        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).IsName("AM_Death"));
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        transform.position = playerController.respawn[playerController.respawnNum].position;
        rb.isKinematic = false;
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
