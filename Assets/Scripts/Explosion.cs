using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float explosionRadius = 1.5f;
    [SerializeField] int explosionDamage = 5;

    void Start()
    {
        Explode();    
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }

    void Explode()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hit in hitColliders)
        {
            Player player = hit.GetComponent<Player>();
            if (!player) continue;
            player.TakeDamage(explosionDamage);
            break;
        }
    }
}
