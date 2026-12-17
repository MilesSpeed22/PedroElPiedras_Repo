using UnityEngine;

public class TargetPlayer : MonoBehaviour
{
    public GameObject targetPlayer;

    public void TargetActivate()
    {
        targetPlayer.SetActive(true);
    }
    public void TargetDesactivate()
    {
        targetPlayer.SetActive(false);
    }

}
