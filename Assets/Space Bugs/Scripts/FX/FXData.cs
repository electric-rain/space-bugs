using UnityEngine;

namespace SpaceBugs
{
    [CreateAssetMenu(fileName = "FXData", menuName = "Scriptable Objects/FXData")]
    public class FXData : ScriptableObject
    {
        public string EffectName;
        public GameObject EffectPrefab;
        public float Duration = 2f;

        [Header("Audio")]
        public AudioClip Sound;
    }
}
