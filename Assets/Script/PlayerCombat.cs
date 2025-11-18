using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public bool hasSword = false;
    public bool isAttacking = false;

    [Header("Sword")]
    public Transform swordHolder;     // Assign hand position
    private GameObject equippedSword;

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public float attackDelay = 0.4f;

    void Update()
    {
        // Player attacks only if sword is equipped
        if (hasSword && Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    void Attack()
    {
        isAttacking = true;

        // Check zombies around player
        Collider[] hit = Physics.OverlapSphere(
            transform.position + transform.forward,
            attackRange
        );

        foreach (Collider col in hit)
        {
            if (col.CompareTag("Zombie"))
            {
                Destroy(col.gameObject);                     // kill zombie
                FindAnyObjectByType<GemManager>()
                    ?.AddZombieKill();                      // update kills
            }
        }

        Invoke(nameof(ResetAttack), attackDelay);
    }

    void ResetAttack()
    {
        isAttacking = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sword"))
        {
            EquipSword(other.gameObject);
        }
    }

    void EquipSword(GameObject sword)
    {
        hasSword = true;
        equippedSword = sword;

        // Attach to hand
        sword.transform.SetParent(swordHolder);
        sword.transform.localPosition = Vector3.zero;

        // Rotate sword on Y-axis (you asked for this)
        sword.transform.localRotation = Quaternion.Euler(0, 90f, 0);

        // Turn off physics on the sword
        if (sword.TryGetComponent<Rigidbody>(out var rb))
            rb.isKinematic = true;

        if (sword.TryGetComponent<Collider>(out var col))
            col.enabled = false;
    }

    // Debug: shows attack radius in SceneView
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward, attackRange);
    }
}
