using UnityEngine;

namespace SpaceBugs
{
    public class FXManager : MonoBehaviour
    {
        public static FXManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnEnable() => GameEvents.OnExplosion += PlayExplosion;
        private void OnDisable() => GameEvents.OnExplosion -= PlayExplosion;

        private void PlayExplosion(FXData fxData, Vector3 position)
        {
            if (fxData == null || fxData.EffectPrefab == null) return;

            GameObject fxObj = Instantiate(fxData.EffectPrefab, position, Quaternion.identity);
            Destroy(fxObj, fxData.Duration);

            if (fxData.Sound != null)
                AudioSource.PlayClipAtPoint(fxData.Sound, position);
        }
    }
}