using UnityEngine;

namespace ShadowBlossom
{
    public class LuxGridManager : MonoBehaviour
    {
        public static LuxGridManager Instance;
        public Vector2Int gridSize = new Vector2Int(64, 64);
        public float cellSize = 2f;
        public AnimationCurve decayCurve = AnimationCurve.Linear(0, 1, 1, 0);

        private float[,] _luxValues;
        private Vector3 _origin;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _luxValues = new float[gridSize.x, gridSize.y];
            _origin = transform.position;
        }

        public void ClearGrid()
        {
            for (int x = 0; x < gridSize.x; x++)
            for (int y = 0; y < gridSize.y; y++)
                _luxValues[x, y] = 0f;
        }

        public void AddLight(Vector3 worldPos, float radius, float intensity)
        {
            Vector2Int center = WorldToCell(worldPos);
            int cells = Mathf.CeilToInt(radius / cellSize);
            for (int x = -cells; x <= cells; x++)
            {
                for (int y = -cells; y <= cells; y++)
                {
                    Vector2Int idx = new Vector2Int(center.x + x, center.y + y);
                    if (!IsInside(idx)) continue;
                    float dist = Vector2.Distance(idx * cellSize, center * cellSize);
                    if (dist > radius) continue;
                    float value = intensity * decayCurve.Evaluate(dist / radius);
                    _luxValues[idx.x, idx.y] = Mathf.Clamp(_luxValues[idx.x, idx.y] + value, 0f, 100f);
                }
            }
        }

        public float SampleLux(Vector3 worldPos)
        {
            Vector2Int cell = WorldToCell(worldPos);
            if (!IsInside(cell)) return 0f;
            return _luxValues[cell.x, cell.y];
        }

        private Vector2Int WorldToCell(Vector3 pos)
        {
            Vector3 local = pos - _origin;
            int x = Mathf.FloorToInt(local.x / cellSize + gridSize.x * 0.5f);
            int y = Mathf.FloorToInt(local.z / cellSize + gridSize.y * 0.5f);
            return new Vector2Int(x, y);
        }

        private bool IsInside(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < gridSize.x && cell.y >= 0 && cell.y < gridSize.y;
        }
    }
}
