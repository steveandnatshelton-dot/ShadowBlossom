using System.Collections.Generic;
using UnityEngine;

namespace ShadowBlossom
{
    public class WeaponInventory : MonoBehaviour
    {
        public WeaponDefinition defaultWeapon;
        public List<WeaponDefinition> unlocked = new List<WeaponDefinition>();
        public WeaponDefinition equipped;

        private void Awake()
        {
            if (defaultWeapon != null)
            {
                unlocked.Add(defaultWeapon);
                equipped = defaultWeapon;
                ApplyWeaponStats(defaultWeapon);
            }
        }

        public void UnlockWeapon(WeaponDefinition def)
        {
            if (!unlocked.Contains(def))
                unlocked.Add(def);
        }

        public void EquipWeapon(WeaponDefinition def)
        {
            if (!unlocked.Contains(def)) return;
            equipped = def;
            ApplyWeaponStats(def);
        }

        private void ApplyWeaponStats(WeaponDefinition def)
        {
            var combat = GetComponent<PlayerCombat>();
            combat.lightAttack.damage = def.lightDamage;
            combat.lightAttack.duration = 1f / def.attackSpeed;
            combat.heavyAttack.damage = def.heavyDamage;
        }
    }
}
