using System;
using UnityEngine;

namespace SpaceBugs
{
    public class EnemyHealth : MonoBehaviour
    {
        public event Action<EnemyHealth, GameObject> OnDied;

        private GameObject _myPrefab;
        private int _currentHealth;

        public void Setup(int maxHealth, GameObject prefab)
        {
            _currentHealth = maxHealth;
            _myPrefab = prefab;
        }

        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;

            if (_currentHealth <= 0)
            {
                OnDied?.Invoke(this, _myPrefab);
            }
        }
    }
}
