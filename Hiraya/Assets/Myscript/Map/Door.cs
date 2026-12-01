using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] Transform goTo;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out Player player)) return;
        player.transform.position = goTo.position;
        player.GetComponent<Rigidbody>().position = goTo.position;
    }
}