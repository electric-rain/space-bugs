
using System;
using UnityEngine;

namespace SpaceBugs
{
    public static class GameEvents
    {
        public static event Action<SpawnSlotData> OnSpawnSlotRequested;
        public static void RequestSpawnSlot(SpawnSlotData slot) => OnSpawnSlotRequested?.Invoke(slot);

        public static event Action<Vector2> OnSlotCleared;
        public static void SlotCleared(Vector2 position) => OnSlotCleared?.Invoke(position);

        public static event Action<FXData, Vector3> OnExplosion;
        public static void Explosion(FXData fx, Vector3 pos) => OnExplosion?.Invoke(fx, pos);
    }
}
