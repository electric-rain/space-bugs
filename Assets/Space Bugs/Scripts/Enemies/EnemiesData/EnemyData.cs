using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        public string EnemyName;
        public GameObject EnemyPrefab;
        
        public int MaxHealth;
        public int Damage;
        public float MoveSpeed;
    }
}
