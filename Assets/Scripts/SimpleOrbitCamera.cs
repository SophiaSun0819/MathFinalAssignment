using UnityEngine;

public class SimpleOrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 14f;
    public float xSpeed = 120f;
    public float ySpeed = 80f;
    public float yMinLimit = -10f;
    public float yMaxLimit = 80f;

    float x = 45f;
    float y = 25f;

    void Start()
    {
        if (target == null)
        {
            var t = new GameObject("CameraTarget");
            t.transform.position = Vector3.zero;
            target = t.transform;
        }
        UpdateCamera();
    }

    void LateUpdate()
    {
        if (Input.GetMouseButton(1)) // hold right mouse
        {
            x += Input.GetAxis("Mouse X") * xSpeed * 0.02f;
            y -= Input.GetAxis("Mouse Y") * ySpeed * 0.02f;
            y = Mathf.Clamp(y, yMinLimit, yMaxLimit);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            distance = Mathf.Clamp(distance - scroll * 8f, 12.8f, 25f);
        }

        UpdateCamera();
    }

    void UpdateCamera()
    {
        Quaternion rot = Quaternion.Euler(y, x, 0);
        Vector3 pos = target.position + rot * new Vector3(0, 0, -distance);

        transform.position = pos;
        transform.rotation = rot;
    }
}
