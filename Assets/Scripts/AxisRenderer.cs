using UnityEngine;

namespace TransformVisualizer
{
    public class AxisRenderer : MonoBehaviour
    {
        [Header("Axis Settings")]
        public float axisLength = 10f;
        public float axisThickness = 0.08f;
        public bool showTicks = true;
        public int tickCount = 10;
        
        private LineRenderer xAxis, yAxis, zAxis;
        private GameObject xLabel, yLabel, zLabel;
        
        private void Start()
        {
            CreateAxes();
            CreateLabels();
            if (showTicks)
            {
                CreateTicks();
            }
        }
        
        private void CreateAxes()
        {
            // X Axis (Red)
            xAxis = CreateAxis("X-Axis", Color.red, Vector3.right);
            
            // Y Axis (Green)  
            yAxis = CreateAxis("Y-Axis", Color.green, Vector3.up);
            
            // Z Axis (Blue)
            zAxis = CreateAxis("Z-Axis", Color.blue, Vector3.forward);
        }
        
        private LineRenderer CreateAxis(string name, Color color, Vector3 direction)
        {
            GameObject axisObj = new GameObject(name);
            axisObj.transform.SetParent(transform);
            axisObj.transform.localPosition = Vector3.zero;
            
            LineRenderer lr = axisObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = color;
            lr.endColor = color;
            lr.startWidth = axisThickness;
            lr.endWidth = axisThickness;
            lr.positionCount = 2;
            
            lr.SetPosition(0, -direction * axisLength);
            lr.SetPosition(1, direction * axisLength);
            
            return lr;
        }
        
        private void CreateLabels()
        {
            // Labels will be created in Scene View via Gizmos
        }
        
        private void CreateTicks()
        {
            for (int i = -tickCount; i <= tickCount; i++)
            {
                if (i == 0) continue;
                
                float pos = i;
                
                // X axis ticks
                CreateTickMark(new Vector3(pos, 0, 0), Vector3.up, 0.2f, Color.red);
                
                // Y axis ticks
                CreateTickMark(new Vector3(0, pos, 0), Vector3.right, 0.2f, Color.green);
                
                // Z axis ticks
                CreateTickMark(new Vector3(0, 0, pos), Vector3.up, 0.2f, Color.blue);
            }
        }
        
        private void CreateTickMark(Vector3 position, Vector3 direction, float size, Color color)
        {
            GameObject tickObj = new GameObject("Tick");
            tickObj.transform.SetParent(transform);
            tickObj.transform.localPosition = position;
            
            LineRenderer lr = tickObj.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = color * 0.5f;
            lr.endColor = color * 0.5f;
            lr.startWidth = axisThickness * 0.5f;
            lr.endWidth = axisThickness * 0.5f;
            lr.positionCount = 2;
            
            lr.SetPosition(0, position - direction * size * 0.5f);
            lr.SetPosition(1, position + direction * size * 0.5f);
        }
        
        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            // Draw axis labels
            UnityEditor.Handles.Label(Vector3.right * axisLength * 1.1f, "X");
            UnityEditor.Handles.Label(Vector3.up * axisLength * 1.1f, "Y");
            UnityEditor.Handles.Label(Vector3.forward * axisLength * 1.1f, "Z");
            
            // Draw tick labels
            if (showTicks)
            {
                for (int i = -tickCount; i <= tickCount; i++)
                {
                    if (i == 0) continue;
                    UnityEditor.Handles.Label(new Vector3(i, -0.5f, 0), i.ToString());
                    UnityEditor.Handles.Label(new Vector3(-0.5f, i, 0), i.ToString());
                    UnityEditor.Handles.Label(new Vector3(0, -0.5f, i), i.ToString());
                }
            }
#endif
        }
    }
}