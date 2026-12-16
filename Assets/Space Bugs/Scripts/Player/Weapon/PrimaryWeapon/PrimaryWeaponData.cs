using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "PrimaryWeaponData", menuName = "Scriptable Objects/PrimaryWeaponData")]
    public class PrimaryWeaponData : ScriptableObject
    {
        public string WeaponName;

        public GameObject BulletPrefab;
        public float FireRate;
        public int Damage;
        public float BulletSpeed;
        public float LifeTime = 3f;
    }
}
