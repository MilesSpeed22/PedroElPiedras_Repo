using UnityEngine;
using UnityEngine.VFX;

public class MeteorDeath : MonoBehaviour
{
    [SerializeField] VisualEffect meteor;

    private void Update()
    {
        if (meteor.aliveParticleCount == 0 && !meteor.HasAnySystemAwake()) gameObject.SetActive(false);
    }
}
