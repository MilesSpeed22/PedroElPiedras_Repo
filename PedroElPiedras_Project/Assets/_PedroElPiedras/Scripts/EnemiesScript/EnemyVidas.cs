using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.VFX;

public class EnemyVidas : MonoBehaviour
{
    [SerializeField] public float vidas = 3f;
   
    public PlayerController playerController;
    [SerializeField] VisualEffect deathEffect;
    [SerializeField] Animator anim;
    
    [SerializeField] SkinnedMeshRenderer enemyModel;
    [SerializeField] Rigidbody rb;

    [Header("debug")]
    public bool dead;
    public bool damage;

    public GameObject Energia;
    public Transform enemyPoss;
    public bool muerto = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
       
    }
    void Update()
    {
        if (vidas <= 0)
        {
            StartCoroutine(DeathCoroutine());
        }

        if (dead) vidas = 0;
        if (damage) Damage();
    }

    public void Damage()
    {
        vidas--;
        StartCoroutine(DamageCoroutine());
        StartCoroutine(EnemyBlink());
    }
   

    IEnumerator DamageCoroutine()
    {
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;

        anim.SetTrigger("Damage");

        yield return new WaitForSeconds(0.2f);

        rb.gameObject.SetActive(true);
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    IEnumerator EnemyBlink()
    {
        for (int i = 0; i < 6; i++)
        {
            enemyModel.enabled = !enemyModel.enabled;
            yield return new WaitForSeconds(0.15f);
        }

        enemyModel.enabled = true;
    }

    IEnumerator DeathCoroutine()
    {
        if (!muerto)
        {
            Instantiate(Energia, enemyPoss.position, Quaternion.identity);
            muerto = true;
        }
       
        anim.SetBool("Death", true);
        yield return new WaitForSeconds(0.5f);
        deathEffect.Play();
        yield return new WaitForSeconds(0.5f);
        //deathEffect.Stop();
        enemyModel.enabled = false;

        gameObject.SetActive(false);
        anim.SetBool("Death", false);
        playerController.ActualizarObjetivos();
    }
}
