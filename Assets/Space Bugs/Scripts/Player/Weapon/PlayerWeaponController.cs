using TMPro;
using UnityEngine;

namespace SpaceBugs
{
    public class PlayerWeaponController : MonoBehaviour
    {
        [SerializeField] private PrimaryWeapon _primaryWeapon;
        [SerializeField] private PrimaryWeaponData _startWeapon;

        private void Start()
        {
            if (_startWeapon != null)
                _primaryWeapon.SetWeaponData(_startWeapon);
        }

        public void EauipWeapon(PrimaryWeaponData newData)
        {
            _primaryWeapon.SetWeaponData(newData);
        }
    }
}
