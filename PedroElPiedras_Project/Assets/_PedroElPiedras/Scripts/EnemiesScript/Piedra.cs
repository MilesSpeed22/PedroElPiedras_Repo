using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class Piedra : MonoBehaviour
{
    [SerializeField] private int vidas = 1;
    public GameObject targetPlayer;
    public PlayerController playerController;
    [SerializeField] ParticleSystem piedras;
    [SerializeField] GameObject piedra;
    private bool isDying;

    [Header("debug")]
    public bool dead;
    public bool damage;
    void Update()
    {
        if (vidas <= 0 && !isDying)
        {
            StartCoroutine(Death());
        }

        if (dead) vidas = 0;
    }

    public void TargetActivate()
    {
        targetPlayer.SetActive(true);
    }
    public void TargetDesactivate()
    {
        targetPlayer.SetActive(false);
    }

    IEnumerator Death()
    {
        dead = false;
        isDying = true;

        piedra.gameObject.SetActive(false);
        piedras.Play();
        yield return new WaitUntil(() => !piedras.IsAlive());
        piedras.Stop();
    }
}
