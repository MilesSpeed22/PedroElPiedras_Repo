using System;
using System.Collections;
using UnityEngine;

public class DestructibleObject : MonoBehaviour
{

    private Rigidbody rb;
    [SerializeField] GameObject brokenPrefab;
    [SerializeField] float explosiveForce;
    [SerializeField] float explosiveRadius;
    [SerializeField] float pieceFadeSpeed;
    [SerializeField] float pieceDestroyDelay;
    [SerializeField] float pieceSleepCheckDelay;
    public bool destroy;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (destroy) Explode();
    }
    public void Explode()
    {
        if (rb != null)
        {
            Destroy(rb);
        }

        if (TryGetComponent<Collider>(out Collider collider)) collider.enabled = false;
        
        if (TryGetComponent<Renderer>(out Renderer renderer)) renderer.enabled = false;

        GameObject brokenInstance = Instantiate(brokenPrefab, transform.position, transform.rotation);

        Rigidbody[] rigidbodies = brokenInstance.GetComponentsInChildren<Rigidbody>();

        foreach(Rigidbody body in rigidbodies)
        {
            if (rb != null)
            {
                body.linearVelocity = rb.linearVelocity;
            }

            body.AddExplosionForce(explosiveForce, transform.position, explosiveRadius);
        }

        StartCoroutine(FadeOutRigidbodies(rigidbodies));
    }

    private IEnumerator FadeOutRigidbodies(Rigidbody[] rigidbodies)
    {
        WaitForSeconds wait = new WaitForSeconds(pieceSleepCheckDelay);
        int activeRigidbodies = rigidbodies.Length;

        while(activeRigidbodies > 0)
        {
            yield return wait;

            foreach(Rigidbody rigidbody in rigidbodies)
            {
                if (rigidbody.IsSleeping())
                {
                    activeRigidbodies--;
                }
            }
        }

        yield return new WaitForSeconds(pieceDestroyDelay);

        float time = 0;
        Renderer[] renderers = Array.ConvertAll(rigidbodies, GetRendererFromRigidbody);

        foreach(Rigidbody body in rigidbodies)
        {
            Destroy(body.GetComponent<Collider>());
            Destroy(body);
        }

        while(time < 1)
        {
            float step = Time.deltaTime * pieceFadeSpeed;
            foreach(Renderer renderer in renderers)
            {
                renderer.transform.Translate(Vector3.down * (step / renderer.bounds.size.y), Space.World);
            }

            time += step;
            yield return null;
        }

        foreach(Renderer renderer in renderers)
        {
            Destroy(renderer.gameObject);
        }

        Destroy(gameObject);
    }

    private Renderer GetRendererFromRigidbody(Rigidbody rigidbody)
    {
        return rigidbody.GetComponent<Renderer>();
    }
}
