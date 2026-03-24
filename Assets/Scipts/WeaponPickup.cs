using UnityEngine;

namespace ShadowBlossom
{
    public class WeaponPickup : MonoBehaviour
    {
        public WeaponDefinition weapon;
        public bool requireExtractionToUnlock = true;

        private bool _collected;

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (other.TryGetComponent(out WeaponInventory inv))
            {
                _collected = true;
                inv.UnlockWeapon(weapon);
                inv.EquipWeapon(weapon);
                if (other.TryGetComponent(out ExtractionTracker tracker))
                {
                    tracker.RegisterPickup(weapon);
                }
                Destroy(gameObject);
            }
        }
    }
}
