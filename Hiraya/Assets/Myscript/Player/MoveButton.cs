using UnityEngine;
using UnityEngine.EventSystems;

public class MoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] Player player;
    [SerializeField] Vector3 direction;

    public void OnPointerDown(PointerEventData data) => player.Move(direction);
    public void OnPointerUp(PointerEventData data) => player.Move(Vector3.zero);
}