using UnityEngine;

namespace SpaceBugs
{
    public class SecondaryWeapon : MonoBehaviour
    {
        [SerializeField] private Transform _weaponPoint; // Куда спавним префаб оружия
        [SerializeField] private SecondaryWeaponData _currentData; // Текущие данные

        private ISecondaryWeapon _weaponInstance;

        private void Start()
        {
            if (_currentData != null)
                InitializeWeapon(_currentData);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(1))
                Fire();
        }

        public void SetWeaponData(SecondaryWeaponData newData)
        {
            _currentData = newData;
            InitializeWeapon(newData);
        }

        private void InitializeWeapon(SecondaryWeaponData data)
        {
            if (_weaponInstance != null && _weaponInstance is MonoBehaviour oldMono)
                Destroy(oldMono.gameObject);

            if (data == null) return;

            GameObject prefabToSpawn = data.WeaponPrefab != null ? data.WeaponPrefab : data.ProjectilePrefab;

            if (prefabToSpawn != null)
            {
                GameObject weaponObj = Instantiate(prefabToSpawn, _weaponPoint);

                if (weaponObj.TryGetComponent<ISecondaryWeapon>(out var weapon))
                {
                    _weaponInstance = weapon;
                    _weaponInstance.Setup(data);
                }
                else
                {
                    Destroy(weaponObj);
                }
            }
        }

        public void Fire()
        {
            if (_weaponInstance != null)
                _weaponInstance.Fire();
        }
    }
}
