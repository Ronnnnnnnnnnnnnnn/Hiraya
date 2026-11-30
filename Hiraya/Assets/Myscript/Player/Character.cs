using UnityEngine;

public class Character : MonoBehaviour
{
    [System.Serializable]
    class Look { public Sprite front, back, left, right; }

    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Player player;
    [SerializeField] Look boy;
    [SerializeField] Look girl;
    Look look;

    void Start()
    {
        look = GameData.Character == 0 ? boy : girl;
        spriteRenderer.sprite = look.front;
    }

    void Update()
    {
        if (player.Direction == Vector3.forward) spriteRenderer.sprite = look.back;
        else if (player.Direction == Vector3.back) spriteRenderer.sprite = look.front;
        else if (player.Direction == Vector3.left) spriteRenderer.sprite = look.left;
        else if (player.Direction == Vector3.right) spriteRenderer.sprite = look.right;
    }
}