
using System;
using System.Numerics;

namespace SpaceBugs
{
    public static class GameEvents
    {
        public static event Action<SpawnSlotData> OnSpawnSlotRequested;
        public static void RequestSpawnSlot(SpawnSlotData slot) => OnSpawnSlotRequested?.Invoke(slot);

        public static event Action<Vector2> OnSlotCleared;
        public static void SlotCleared(Vector2 position) => OnSlotCleared?.Invoke(position);
    }
}
