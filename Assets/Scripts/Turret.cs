using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform turredHeadTransform;
    [SerializeField] Transform playerTargetTransform;
    [SerializeField] Transform projectileSpawnTransform;
    [SerializeField] float fireRate = 1f;
    [SerializeField] int projectileDamage = 1;
    Player player;

    void Start()
    {
        player = FindFirstObjectByType<Player>();
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        turredHeadTransform.LookAt(playerTargetTransform);
    }

    IEnumerator FireRoutine()
    {
        while(player)
        {
            Projectile projectile = Instantiate(projectilePrefab, 
                                                projectileSpawnTransform.position, 
                                                Quaternion.identity).GetComponent<Projectile>();
            projectile.SetDamage(projectileDamage);
            projectile.transform.LookAt(playerTargetTransform);
            yield return new WaitForSeconds(fireRate);
        }
        
    }
}
