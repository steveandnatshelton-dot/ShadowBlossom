using UnityEngine;

namespace ShadowBlossom
{
    [CreateAssetMenu(menuName = "ShadowBlossom/WeaponDefinition")]
    public class WeaponDefinition : ScriptableObject
    {
        public string weaponId;
        public string displayName;
        public Sprite icon;
        public float lightDamage;
        public float heavyDamage;
        public float attackSpeed;
    }
}
