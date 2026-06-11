using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 50f;
    Rigidbody projectileRigidbody;
    int damage;

    void Awake()
    {
        projectileRigidbody = GetComponent<Rigidbody>();
    }

    void Start()
    {
        projectileRigidbody.linearVelocity = transform.forward * speed;
    }

    public void SetDamage(int damage)
    {
        this.damage = damage;
    }

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        player?.TakeDamage(damage);
        Destroy(this.gameObject);
    }
}
