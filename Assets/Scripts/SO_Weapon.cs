using UnityEngine;

[CreateAssetMenu(fileName = "SO_Weapon", menuName = "Scriptable Objects/SO_Weapon")]
public class SO_Weapon : ScriptableObject
{
    public GameObject weaponPrefab;
    public string WeaponName;
    public int Damage = 1;
    public float FireRate = 0.5f;
    public ParticleSystem HitVFX;
    public bool bIsAutomatic = false;
    public bool bCanZoom = false;
    public float ZoomAmount = 10f;
    public float ZoomRotationSpeed = 0.5f;
    public int MagazineSize = 10;
}
