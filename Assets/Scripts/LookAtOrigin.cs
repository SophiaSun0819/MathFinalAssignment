using UnityEngine;

public class LookAtOrigin : MonoBehaviour
{
    void LateUpdate()
    {
        transform.LookAt(Vector3.zero);
    }
}
