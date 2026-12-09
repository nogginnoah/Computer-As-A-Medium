
using UnityEngine;
using Unity.FPS.Game;
using Unity.FPS.Gameplay;

public class WeaponPickup : MonoBehaviour
{
    public WeaponController WeaponPrefab;

    private void OnTriggerEnter(Collider other)
    {
        PlayerWeaponsManager weaponsManager =
            other.GetComponentInParent<PlayerWeaponsManager>();

        if (weaponsManager != null)
        {
            if (weaponsManager.AddWeapon(WeaponPrefab))
            {
                Destroy(gameObject);
            }
        }
    }
}