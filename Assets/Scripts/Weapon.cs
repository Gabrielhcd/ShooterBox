using Unity.Cinemachine;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] LayerMask interactionLayers;
    CinemachineImpulseSource cinemachineImpulseSource;

    void Awake()
    {
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Shoot(SO_Weapon weaponSO)
    {
        RaycastHit raycastHit;
        muzzleFlash.Play();
        cinemachineImpulseSource.GenerateImpulse();
        
        if (Physics.Raycast(Camera.main.transform.position, 
                            Camera.main.transform.forward, 
                            out raycastHit, 
                            Mathf.Infinity,
                            interactionLayers,
                            QueryTriggerInteraction.Ignore
                            ))
        {
            Enemy enemy = raycastHit.collider.GetComponentInParent<Enemy>();
            enemy?.TakeDamage(weaponSO.Damage);
            Instantiate(weaponSO.HitVFX, raycastHit.point, Quaternion.identity);           
                
        }
        
    }
}
