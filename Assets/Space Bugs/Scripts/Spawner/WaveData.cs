using System.Collections.Generic;
using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "WaveData", menuName = "Scriptable Objects/WaveData")]
    public class WaveData : ScriptableObject
    {
        public string WaveName;

        public List<SpawnSlotData> Slots = new List<SpawnSlotData>();
    }
}
