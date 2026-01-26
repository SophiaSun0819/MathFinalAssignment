using UnityEngine;

namespace TransformVisualizer
{
    public class VectorArrow : MonoBehaviour
    {
        [Header("Vector Settings")]
        public Vector3 vectorValue = new(1, 1, 1);
        public Color arrowColor = Color.red;

        [Header("Visual Settings")]
        public float arrowThickness = 0.1f;
        public float arrowHeadSize = 0.4f;
        public bool showLabel = true;
        public string labelText = "";

        private LineRenderer lineRenderer;
        private GameObject arrowHead;

        private void Start()
        {
            CreateArrow();
        }

        private void Update()
        {
            UpdateArrow();
        }

        private void CreateArrow()
        {
            // Create LineRenderer for arrow shaft
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startWidth = arrowThickness;
            lineRenderer.endWidth = arrowThickness;
            lineRenderer.positionCount = 2;
            lineRenderer.startColor = arrowColor;
            lineRenderer.endColor = arrowColor;

            // Create arrow head (using Cube as arrowhead)
            arrowHead = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arrowHead.name = "ArrowHead";
            arrowHead.transform.SetParent(transform);
            arrowHead.transform.localScale = new Vector3(arrowHeadSize, arrowHeadSize * 0.3f, arrowHeadSize);

            // Set color
            Renderer renderer = arrowHead.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = arrowColor;
        }

        private void UpdateArrow()
        {
            if (lineRenderer == null || arrowHead == null) return;

            // Update line positions
            lineRenderer.SetPosition(0, Vector3.zero);
            lineRenderer.SetPosition(1, vectorValue);

            // Update arrow head position and rotation
            arrowHead.transform.position = vectorValue;

            if (vectorValue.magnitude > 0.01f)
            {
                arrowHead.transform.rotation = Quaternion.LookRotation(vectorValue.normalized);
            }

            // Update colors
            lineRenderer.startColor = arrowColor;
            lineRenderer.endColor = arrowColor;
            arrowHead.GetComponent<Renderer>().material.color = arrowColor;
        }

        public void SetVector(Vector3 newVector)
        {
            vectorValue = newVector;
        }

        public void SetColor(Color newColor)
        {
            arrowColor = newColor;
            if (lineRenderer != null)
            {
                lineRenderer.startColor = newColor;
                lineRenderer.endColor = newColor;
            }
            if (arrowHead != null)
            {
                arrowHead.GetComponent<Renderer>().material.color = newColor;
            }
        }

        private void OnDrawGizmos()
        {
            if (showLabel && vectorValue.magnitude > 0.01f)
            {
#if UNITY_EDITOR
                UnityEditor.Handles.Label(vectorValue, labelText + $"\n({vectorValue.x:F1}; {vectorValue.y:F1}; {vectorValue.z:F1})");
#endif
            }
        }
    }
}