using UnityEngine;
using SpaceBugs; // Твой namespace

namespace SpaceBusg
{
    public class SpawnManager : MonoBehaviour
    {
        [SerializeField] private WaveData _currentWave;
        [SerializeField] private float _timeBetweenSlots = 3f;

        private int _currentSlotIndex = 0;
        private float _nextSpawnTime;

        private void Start()
        {
            _nextSpawnTime = Time.time + 1f;
        }

        private void Update()
        {
            if (_currentSlotIndex >= _currentWave.Slots.Count) return;

            if (Time.time > _nextSpawnTime)
            {
                GameEvents.RequestSpawnSlot(_currentWave.Slots[_currentSlotIndex]);

                _currentSlotIndex++;

                _nextSpawnTime = Time.time + _timeBetweenSlots;
            }
        }
    }
}