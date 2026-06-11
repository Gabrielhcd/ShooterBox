using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] SO_Weapon weaponSO;

    protected override void OnPickup(ActiveWeapon activeWeapon)
    {
        activeWeapon.SwitchWeapon(weaponSO);
    }
}
