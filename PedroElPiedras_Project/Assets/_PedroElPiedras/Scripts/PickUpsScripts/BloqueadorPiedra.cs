using UnityEngine;

public class BloqueadorPiedra : MonoBehaviour
{
    public RocaRompible rocaRompible;
    public BloqueoPlataformas bloqueoPlataformas;

    
    private void Update()
    {
        if (rocaRompible.vidas <= 0)
        {
            bloqueoPlataformas.DesbloquearPlatformInvoque();
        }
    }
}
