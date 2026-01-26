using UnityEngine;
using UnityEngine.UI;

namespace TransformVisualizer
{
    public class TransformController : MonoBehaviour
    {
        [Header("Transform Parameters")]
        public Vector3 translation = Vector3.zero;
        public Vector3 rotation = Vector3.zero;
        public Vector3 scale = Vector3.one;

        [Header("Control Settings")]
        public float translationSpeed = 0.1f;
        public float rotationSpeed = 5f;
        public float scaleSpeed = 0.1f;

        [Header("UI References")]
        public Text infoText;

        private void Start()
        {
            // Initialize transform
            ApplyTransform();
        }

        private void Update()
        {
            HandleInput();
            ApplyTransform();
            UpdateUI();
        }

        private void HandleInput()
        {
            // Translation - Arrow Keys
            if (Input.GetKey(KeyCode.LeftArrow))
                translation.x -= translationSpeed;
            if (Input.GetKey(KeyCode.RightArrow))
                translation.x += translationSpeed;
            if (Input.GetKey(KeyCode.UpArrow))
                translation.y += translationSpeed;
            if (Input.GetKey(KeyCode.DownArrow))
                translation.y -= translationSpeed;

            // Translation - W/S for Z axis
            if (Input.GetKey(KeyCode.W))
                translation.z += translationSpeed;
            if (Input.GetKey(KeyCode.S))
                translation.z -= translationSpeed;

            // Rotation - Q/E for Y axis
            if (Input.GetKey(KeyCode.Q))
                rotation.y -= rotationSpeed;
            if (Input.GetKey(KeyCode.E))
                rotation.y += rotationSpeed;

            // Rotation - Z/X for X axis
            if (Input.GetKey(KeyCode.Z))
                rotation.x -= rotationSpeed;
            if (Input.GetKey(KeyCode.X))
                rotation.x += rotationSpeed;

            // Rotation - C/V for Z axis
            if (Input.GetKey(KeyCode.C))
                rotation.z -= rotationSpeed;
            if (Input.GetKey(KeyCode.V))
                rotation.z += rotationSpeed;

            // Scale - A/D
            if (Input.GetKey(KeyCode.A))
            {
                scale -= Vector3.one * scaleSpeed;
                scale = Vector3.Max(scale, Vector3.one * 0.1f); // Minimum scale
            }
            if (Input.GetKey(KeyCode.D))
            {
                scale += Vector3.one * scaleSpeed;
                scale = Vector3.Min(scale, Vector3.one * 5f); // Maximum scale
            }

            // Reset - R key
            if (Input.GetKeyDown(KeyCode.R))
            {
                translation = Vector3.zero;
                rotation = Vector3.zero;
                scale = Vector3.one;
            }
        }

        private void ApplyTransform()
        {
            transform.localPosition = translation;
            transform.localRotation = Quaternion.Euler(rotation);
            transform.localScale = scale;
        }

        private void UpdateUI()
        {
            if (infoText != null)
            {
                Matrix4x4 trs = Matrix4x4.TRS(translation, Quaternion.Euler(rotation), scale);
                
                infoText.text = $"3D Geometric Transformation Visualizer\n\n" +
                    $"Translation: ({translation.x:F2}, {translation.y:F2}, {translation.z:F2})\n" +
                    $"Rotation: ({rotation.x:F1}°, {rotation.y:F1}°, {rotation.z:F1}°)\n" +
                    $"Scale: ({scale.x:F2}, {scale.y:F2}, {scale.z:F2})\n\n" +
                    $"Transform Matrix:\n" +
                    $"[{trs.m00:F2} {trs.m01:F2} {trs.m02:F2} {trs.m03:F2}]\n" +
                    $"[{trs.m10:F2} {trs.m11:F2} {trs.m12:F2} {trs.m13:F2}]\n" +
                    $"[{trs.m20:F2} {trs.m21:F2} {trs.m22:F2} {trs.m23:F2}]\n" +
                    $"[{trs.m30:F2} {trs.m31:F2} {trs.m32:F2} {trs.m33:F2}]\n\n" +
                    $"Controls:\n" +
                    $"Arrow Keys: Move XY  |  W/S: Move Z\n" +
                    $"Q/E: Rotate Y  |  Z/X: Rotate X  |  C/V: Rotate Z\n" +
                    $"A/D: Scale  |  R: Reset";
            }
        }

        private void OnGUI()
        {
            // Fallback UI if Text component is not assigned
            if (infoText == null)
            {
                GUI.Box(new Rect(10, 10, 400, 300), "");
                
                Matrix4x4 trs = Matrix4x4.TRS(translation, Quaternion.Euler(rotation), scale);
                
                GUIStyle style = new GUIStyle(GUI.skin.label);
                style.fontSize = 12;
                style.normal.textColor = Color.white;
                
                string info = $"3D Geometric Transformation Visualizer\n\n" +
                    $"Translation: ({translation.x:F2}, {translation.y:F2}, {translation.z:F2})\n" +
                    $"Rotation: ({rotation.x:F1}°, {rotation.y:F1}°, {rotation.z:F1}°)\n" +
                    $"Scale: ({scale.x:F2}, {scale.y:F2}, {scale.z:F2})\n\n" +
                    $"Transform Matrix:\n" +
                    $"[{trs.m00:F2} {trs.m01:F2} {trs.m02:F2} {trs.m03:F2}]\n" +
                    $"[{trs.m10:F2} {trs.m11:F2} {trs.m12:F2} {trs.m13:F2}]\n" +
                    $"[{trs.m20:F2} {trs.m21:F2} {trs.m22:F2} {trs.m23:F2}]\n" +
                    $"[{trs.m30:F2} {trs.m31:F2} {trs.m32:F2} {trs.m33:F2}]\n\n" +
                    $"Controls:\n" +
                    $"Arrow Keys: Move XY  |  W/S: Move Z\n" +
                    $"Q/E: Rotate Y  |  Z/X: Rotate X  |  C/V: Rotate Z\n" +
                    $"A/D: Scale  |  R: Reset";
                
                GUI.Label(new Rect(20, 20, 380, 280), info, style);
            }
        }
    }
}