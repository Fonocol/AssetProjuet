using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    private Counter counter;


    private void Start()
    {
        counter = FindAnyObjectByType<Counter>(FindObjectsInactive.Include);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (counter != null) counter.AddValue(coinValue);
            Destroy(gameObject);
        }
    }
}