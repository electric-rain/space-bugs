using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "SecondaryWeaponData", menuName = "Scriptable Objects/SecondaryWeaponData")]
    public class SecondaryWeaponData : ScriptableObject
    {
        public GameObject ProjectilePrefab;
        public GameObject WeaponPrefab;

        public float Cooldown = 1f;
        public float FireRate = 0.2f;
        public int Damage = 10;
        public int MaxAmmo = 10;

        [Header("Projectile Settings (For N_M_Bubble)")]
        public float ProjectileSpeed = 10f;
        public float ExplosionRadius = 3f;
    }
}
