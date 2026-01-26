using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TransformVisualizer
{
    public class VectorMathUI : MonoBehaviour
    {
        [Header("Vector A Inputs")]
        public TMP_InputField axInput;
        public TMP_InputField ayInput;
        public TMP_InputField azInput;

        [Header("Vector B Inputs")]
        public TMP_InputField bxInput;
        public TMP_InputField byInput;
        public TMP_InputField bzInput;

        [Header("Buttons")]
        public Button applyButton;
        public Button addButton;
        public Button subtractButton;
        public Button dotButton;
        public Button crossButton;
        public Button resetButton;

        [Header("Output UI")]
        public TextMeshProUGUI resultText;

        [Header("Arrows")]
        public VectorArrow vectorAArrow;
        public VectorArrow vectorBArrow;
        public VectorArrow resultArrow;

        [Header("Defaults")]
        public Vector3 defaultA = new Vector3(1, 0, 0);
        public Vector3 defaultB = new Vector3(0, 1, 0);

        private void Start()
        {
            if (applyButton != null) applyButton.onClick.AddListener(ApplyVectorsFromUI);
            if (addButton != null) addButton.onClick.AddListener(Add);
            if (subtractButton != null) subtractButton.onClick.AddListener(Subtract);
            if (dotButton != null) dotButton.onClick.AddListener(Dot);
            if (crossButton != null) crossButton.onClick.AddListener(Cross);
            if (resetButton != null) resetButton.onClick.AddListener(ResetAll);

            SetVectorA(defaultA);
            SetVectorB(defaultB);
            UpdateUIFromVectors();

            SetResultText("Enter Vector A and Vector B, then choose 'Apply Vectors' then an operation.");
        }

        // =====================
        // Operations
        // =====================

        public void ApplyVectorsFromUI()
        {
            Vector3 a = ReadVector(axInput, ayInput, azInput);
            Vector3 b = ReadVector(bxInput, byInput, bzInput);

            SetVectorA(a);
            SetVectorB(b);

            ClearResultArrow();
            SetResultText($"A = {FormatVec(a)}\nB = {FormatVec(b)}");
        }

        public void Add()
        {
            Vector3 r = GetA() + GetB();
            ShowVectorResult("A + B", r);
        }

        public void Subtract()
        {
            Vector3 r = GetA() - GetB();
            ShowVectorResult("A - B", r);
        }

        public void Dot()
        {
            float r = Vector3.Dot(GetA(), GetB());
            ClearResultArrow();
            SetResultText($"Dot(A, B) = {r:F3}");
        }

        public void Cross()
        {
            Vector3 r = Vector3.Cross(GetA(), GetB());
            ShowVectorResult("Cross(A, B)", r);
        }

        public void ResetAll()
        {
            SetVectorA(defaultA);
            SetVectorB(defaultB);
            UpdateUIFromVectors();
            ClearResultArrow();
            SetResultText("Reset to default vectors.");
        }

        // =====================
        // Helpers
        // =====================

        private Vector3 GetA() => vectorAArrow != null ? vectorAArrow.vectorValue : Vector3.zero;
        private Vector3 GetB() => vectorBArrow != null ? vectorBArrow.vectorValue : Vector3.zero;

        private void SetVectorA(Vector3 v)
        {
            if (vectorAArrow == null) return;
            vectorAArrow.SetVector(v);
            vectorAArrow.labelText = "A";
        }

        private void SetVectorB(Vector3 v)
        {
            if (vectorBArrow == null) return;
            vectorBArrow.SetVector(v);
            vectorBArrow.labelText = "B";
        }

        private void ShowVectorResult(string title, Vector3 r)
        {
            if (resultArrow != null)
            {
                resultArrow.SetVector(r);
                resultArrow.labelText = "Result";
            }

            SetResultText($"{title} = {FormatVec(r)}");
        }

        private void ClearResultArrow()
        {
            if (resultArrow != null)
                resultArrow.SetVector(Vector3.zero);
        }

        private void UpdateUIFromVectors()
        {
            Vector3 a = GetA();
            Vector3 b = GetB();

            SetInput(axInput, a.x);
            SetInput(ayInput, a.y);
            SetInput(azInput, a.z);

            SetInput(bxInput, b.x);
            SetInput(byInput, b.y);
            SetInput(bzInput, b.z);
        }

        private static Vector3 ReadVector(
            TMP_InputField x,
            TMP_InputField y,
            TMP_InputField z)
        {
            return new Vector3(
                ParseFloat(x, 0),
                ParseFloat(y, 0),
                ParseFloat(z, 0)
            );
        }

        private static float ParseFloat(TMP_InputField field, float fallback)
        {
            if (field == null) return fallback;
            if (float.TryParse(field.text, out float value)) return value;
            return fallback;
        }

        private static void SetInput(TMP_InputField field, float value)
        {
            if (field != null)
                field.text = value.ToString("F2");
        }

        private void SetResultText(string msg)
        {
            if (resultText != null)
                resultText.text = msg;
        }

        private static string FormatVec(Vector3 v)
        {
            return $"({v.x:F2}, {v.y:F2}, {v.z:F2})";
        }
    }
}
