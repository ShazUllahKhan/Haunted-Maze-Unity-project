using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        FollowPlayer();
    }

    void FollowPlayer()
    {
        if (player == null) return;

        // Look at player
        transform.LookAt(player);

        // Move toward player
        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Game Over
            GemManager gm = FindAnyObjectByType<GemManager>();
            gm.GameOver();

            // Hide player
            other.gameObject.SetActive(false);
        }
    }
}

