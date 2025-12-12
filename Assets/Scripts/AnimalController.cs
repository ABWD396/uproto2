using System;
using UnityEngine;

public class AnimalController : MonoBehaviour
{
    public RectTransform healthBar;
    public int maxHungerPoint = 10;
    private int hungerPoint = 0;
    private float barStep;


    private void Start()
    {
        barStep = 100 / maxHungerPoint;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            TakeHit();
        }
    }

    private void TakeHit()
    {
        hungerPoint++;
        if (hungerPoint >= maxHungerPoint)
        {
            Destroy(gameObject);
            return;
        }
        healthBar.offsetMin = new Vector2(barStep * hungerPoint, 0);
    }
}
