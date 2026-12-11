using UnityEngine;

public class BloqueoPlataformas : MonoBehaviour
{
    public PlatformInvoque01 platforminvoque;

    private void Start()
    {
        platforminvoque = GetComponent<PlatformInvoque01>();
        platforminvoque.desbloqueado = false;
    }
    public void DesbloquearPlatformInvoque()
    {
        platforminvoque.desbloqueado = true;
    }
}
