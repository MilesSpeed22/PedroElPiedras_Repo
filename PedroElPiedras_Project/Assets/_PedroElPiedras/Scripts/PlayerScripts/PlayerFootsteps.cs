using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public ParticleSystem handParticles;
    public ParticleSystem jumpParticles;

    public void HandParticles()
    {
        handParticles.Play();
    }

    public void JumpParticles()
    {
        jumpParticles.Play();
    }
}
