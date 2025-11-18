using UnityEngine;

public class Gem : MonoBehaviour
{
    public float rotationSpeed = 100f;

    void Update()
    {
        // Spin the gem
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Tell GemManager we collected this gem
            GemManager gm = FindAnyObjectByType<GemManager>();
            if (gm != null)
            {
                gm.AddGem();  // increment gems and update UI
            }

            // Destroy the gem
            Destroy(gameObject);
        }
    }
}
