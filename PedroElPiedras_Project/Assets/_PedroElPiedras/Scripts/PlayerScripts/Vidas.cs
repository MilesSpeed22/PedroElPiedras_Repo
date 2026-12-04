using System;
using System.Collections;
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

    public GameObject[] healPickUps;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMesh = GetComponentInChildren<SkinnedMeshRenderer>();
    }
   
     public void ResetHealPickUp()
    {
        for (int i = 0; i < healPickUps.Length; i++)
        {
            healPickUps[i].SetActive(true);
        }
    }
    public void Golpeado( float damage)
    {
        if(Time.time > damageRateTime)
        {
            vida -= damage;
            vida = Mathf.Clamp(vida, 0, maxVida);
            StartCoroutine(Blink());
            ActualizarBarraVida();
            if (vida <= 0)
            {
                transform.position = playerController.respawn[playerController.respawnNum].position;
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
