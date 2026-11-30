using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 18f, -9.6f);

    void LateUpdate() => transform.position = target.position + offset;
}
