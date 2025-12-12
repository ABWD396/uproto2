using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    public float spawnRate = 0.2f;
    public float lastRateTime = 0;

    // Update is called once per frame
    void Update()
    {
        // On spacebar press, send dog
        if (Input.GetKeyDown(KeyCode.Space) && lastRateTime == 0)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            lastRateTime = spawnRate;
        }

        lastRateTime -= Time.deltaTime;
        if (lastRateTime < 0)
        {
            lastRateTime = 0;
        }
    }
}
