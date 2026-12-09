using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "SpawnSlotData", menuName = "Scriptable Objects/SpawnSlotData")]
    public class SpawnSlotData : ScriptableObject
    {
        public float SpanwX;
        public float SpawnY = 16f;
        public Vector2 SlotPosition;
        public EnemyData EnemyType;
        public int Count;
        public float Spacing = 2.2f;
    }
}
