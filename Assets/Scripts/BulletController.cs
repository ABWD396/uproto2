using UnityEngine;

public class BulletController : MonoBehaviour
{
    private PlayerController player;

    public void setPlayer(PlayerController player) { 
        this.player = player;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) {
            player.LandHit();
        }
        if (other.CompareTag("Aggressive"))
        {
            player.LandHit();
        }
    }
}
