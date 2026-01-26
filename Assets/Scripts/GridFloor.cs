using UnityEngine;

namespace TransformVisualizer
{
    public class GridFloor : MonoBehaviour
    {
        [Header("Grid Settings")]
        public int gridSize = 10;
        public float cellSize = 1f;
        public Color gridColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        public float lineWidth = 0.02f;

        private void OnDrawGizmos()
        {
            Gizmos.color = gridColor;

            // Draw grid lines
            for (int x = -gridSize; x <= gridSize; x++)
            {
                Vector3 start = new Vector3(x * cellSize, 0, -gridSize * cellSize);
                Vector3 end = new Vector3(x * cellSize, 0, gridSize * cellSize);
                Gizmos.DrawLine(start, end);
            }

            for (int z = -gridSize; z <= gridSize; z++)
            {
                Vector3 start = new Vector3(-gridSize * cellSize, 0, z * cellSize);
                Vector3 end = new Vector3(gridSize * cellSize, 0, z * cellSize);
                Gizmos.DrawLine(start, end);
            }
        }
    }
}