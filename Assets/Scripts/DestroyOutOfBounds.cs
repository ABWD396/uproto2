using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound = 30;
    private float lowerBound = -10;

    public PlayerController player;

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
            if (player)
            {
                player.TakeHit();
            }
            Destroy(gameObject);
        }

        if (transform.position.x > topBound || transform.position.x < lowerBound)
        {
            Destroy(gameObject);
        }
    }
}
