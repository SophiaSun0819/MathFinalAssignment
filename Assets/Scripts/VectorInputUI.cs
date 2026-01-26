using UnityEngine;
using UnityEngine.UI;

namespace TransformVisualizer
{
    public class VectorInputUI : MonoBehaviour
    {
        [Header("UI References")]
        public InputField xInput;
        public InputField yInput;
        public InputField zInput;
        public Button applyButton;
        public Text vectorLabel;
        
        [Header("Target")]
        public VectorArrow targetArrow;
        
        private void Start()
        {
            if (applyButton != null)
            {
                applyButton.onClick.AddListener(OnApplyClicked);
            }
            
            // Initialize with current vector
            if (targetArrow != null)
            {
                UpdateInputFields(targetArrow.vectorValue);
            }
        }
        
        private void OnApplyClicked()
        {
            if (targetArrow == null) return;
            
            float x = ParseFloat(xInput.text, 0);
            float y = ParseFloat(yInput.text, 0);
            float z = ParseFloat(zInput.text, 0);
            
            Vector3 newVector = new Vector3(x, y, z);
            targetArrow.SetVector(newVector);
            
            UpdateVectorLabel(newVector);
        }
        
        private float ParseFloat(string text, float defaultValue)
        {
            if (float.TryParse(text, out float result))
            {
                return result;
            }
            return defaultValue;
        }
        
        private void UpdateInputFields(Vector3 vector)
        {
            if (xInput != null) xInput.text = vector.x.ToString("F1");
            if (yInput != null) yInput.text = vector.y.ToString("F1");
            if (zInput != null) zInput.text = vector.z.ToString("F1");
        }
        
        private void UpdateVectorLabel(Vector3 vector)
        {
            if (vectorLabel != null)
            {
                vectorLabel.text = $"Vector: ({vector.x:F1}, {vector.y:F1}, {vector.z:F1})";
            }
        }
    }
}