using UnityEngine;

namespace TransformVisualizer
{
    public class CoordinateAxes : MonoBehaviour
    {
        [Header("Axes Settings")]
        public float axisLength = 5f;
        public float arrowSize = 0.3f;
        public bool showLabels = true;

        private void OnDrawGizmos()
        {
            // X Axis (Red)
            Gizmos.color = Color.red;
            Gizmos.DrawLine(Vector3.zero, Vector3.right * axisLength);
            DrawArrow(Vector3.zero, Vector3.right, axisLength, arrowSize);

            // Y Axis (Green)
            Gizmos.color = Color.green;
            Gizmos.DrawLine(Vector3.zero, Vector3.up * axisLength);
            DrawArrow(Vector3.zero, Vector3.up, axisLength, arrowSize);

            // Z Axis (Blue)
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(Vector3.zero, Vector3.forward * axisLength);
            DrawArrow(Vector3.zero, Vector3.forward, axisLength, arrowSize);
        }

        private void DrawArrow(Vector3 start, Vector3 direction, float length, float arrowSize)
        {
            Vector3 end = start + direction * length;
            
            // Arrow head
            Vector3 right = Vector3.Cross(direction, Vector3.up);
            if (right.magnitude < 0.1f)
                right = Vector3.Cross(direction, Vector3.right);
            right.Normalize();
            
            Vector3 up = Vector3.Cross(right, direction).normalized;
            
            Gizmos.DrawLine(end, end - direction * arrowSize + right * arrowSize * 0.5f);
            Gizmos.DrawLine(end, end - direction * arrowSize - right * arrowSize * 0.5f);
            Gizmos.DrawLine(end, end - direction * arrowSize + up * arrowSize * 0.5f);
            Gizmos.DrawLine(end, end - direction * arrowSize - up * arrowSize * 0.5f);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (showLabels)
            {
                UnityEditor.Handles.Label(Vector3.right * axisLength, "X");
                UnityEditor.Handles.Label(Vector3.up * axisLength, "Y");
                UnityEditor.Handles.Label(Vector3.forward * axisLength, "Z");
            }
        }
#endif
    }
}