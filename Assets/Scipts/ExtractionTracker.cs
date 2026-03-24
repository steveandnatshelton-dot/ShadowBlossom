using System.Collections.Generic;
using UnityEngine;

namespace ShadowBlossom
{
    public class ExtractionTracker : MonoBehaviour
    {
        private HashSet<string> _weaponsCarried = new HashSet<string>();
        public WeaponInventory inventory;

        public void RegisterPickup(WeaponDefinition def)
        {
            _weaponsCarried.Add(def.weaponId);
        }

        public void OnMissionComplete()
        {
            foreach (string id in _weaponsCarried)
            {
                WeaponDefinition def = inventory.unlocked.Find(w => w.weaponId == id);
                if (def != null)
                {
                    // persist unlock to save file
                    Debug.Log($"Weapon {def.displayName} permanently unlocked.");
                }
            }
            _weaponsCarried.Clear();
        }
    }
}
