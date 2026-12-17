using System;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class EnemyVidas : MonoBehaviour
{
    [SerializeField] private float vidas = 3f;
    public GameObject targetPlayer;
    public PlayerController playerController;
    [SerializeField] VisualEffect deathEffect;
    [SerializeField] Animator anim;
    public bool dead;
    [SerializeField] SkinnedMeshRenderer enemyModel;

    private void Start()
    {
        anim = GetComponent<Animator>();
       
    }
    void Update()
    {
        if (vidas <= 0)
        {
            StartCoroutine(DeathCoroutine());
        }

        if (dead) vidas = 0;
    }

    public void Damage()
    {
        vidas--;
    }
    public void TargetActivate()
    {
        targetPlayer.SetActive(true);
    }
    public void TargetDesactivate()
    {
        targetPlayer.SetActive(false);
    }

    IEnumerator DeathCoroutine()
    {
        anim.SetBool("Death", true);
        yield return new WaitForSeconds(0.5f);
        VFXPlay();
        yield return new WaitForSeconds(0.2f);
//        VFXStop();
        playerController.ActualizarObjetivos();
        enemyModel.enabled = false;

        gameObject.SetActive(false);
        anim.SetBool("Death", false);
    }

    public void VFXPlay()
    {
        deathEffect.Stop();
        deathEffect.Reinit();
        deathEffect.Play();
    }

    public void VFXStop()
    {
        deathEffect.Stop();
    }


}
