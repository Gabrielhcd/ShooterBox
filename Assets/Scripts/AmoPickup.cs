using UnityEngine;

public class AmoPickup : Pickup
{
    [SerializeField] int ammoValue = 10;
    protected override void OnPickup(ActiveWeapon activeWeapon)
    {
        activeWeapon.UpdateAmmo(ammoValue);
    }
}
