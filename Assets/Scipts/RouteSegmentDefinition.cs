using UnityEngine;

namespace ShadowBlossom
{
    public enum RoutePhase { Scout, Conflict, Crisis, BossApproach }

    [CreateAssetMenu(menuName = "ShadowBlossom/RouteSegment")]
    public class RouteSegmentDefinition : ScriptableObject
    {
        public RoutePhase phase;
        public GameObject prefab;
        public int baseBasicEnemies = 20;
        public int baseArmoredEnemies = 10;
        public bool hasPigSty;
        public bool hasHiddenWeaponSlot;
    }
}
