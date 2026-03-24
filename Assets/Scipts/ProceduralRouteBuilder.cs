using System.Collections.Generic;
using UnityEngine;

namespace ShadowBlossom
{
    public class ProceduralRouteBuilder : MonoBehaviour
    {
        public List<RouteSegmentDefinition> scoutSegments;
        public List<RouteSegmentDefinition> conflictSegments;
        public List<RouteSegmentDefinition> crisisSegments;
        public List<RouteSegmentDefinition> bossSegments;

        public Transform segmentsParent;
        public Vector3 segmentOffset = new Vector3(0, 0, 40);

        public GameObject pigStyPrefab;
        public GameObject hiddenWeaponPrefab;

        private List<GameObject> _spawned = new List<GameObject>();

        [ContextMenu("Build Route")]
        public void BuildRoute()
        {
            ClearRoute();
            int step = 0;
            SpawnSegment(scoutSegments, step++);
            SpawnSegment(conflictSegments, step++);
            SpawnSegment(crisisSegments, step++);
            SpawnSegment(bossSegments, step++);
        }

        private void SpawnSegment(List<RouteSegmentDefinition> list, int index)
        {
            if (list.Count == 0) return;
            RouteSegmentDefinition def = list[Random.Range(0, list.Count)];
            Vector3 pos = segmentsParent.position + segmentOffset * index;
            GameObject instance = Instantiate(def.prefab, pos, Quaternion.identity, segmentsParent);
            _spawned.Add(instance);

            if (def.hasPigSty && pigStyPrefab)
            {
                Instantiate(pigStyPrefab, pos + new Vector3(5, 0, 0), Quaternion.identity, instance.transform);
            }
            if (def.hasHiddenWeaponSlot && hiddenWeaponPrefab)
            {
                Instantiate(hiddenWeaponPrefab, pos + new Vector3(-5, 0, 0), Quaternion.identity, instance.transform);
            }
        }

        public void ClearRoute()
        {
            foreach (var go in _spawned)
            {
                if (go) DestroyImmediate(go);
            }
            _spawned.Clear();
        }
    }
}
