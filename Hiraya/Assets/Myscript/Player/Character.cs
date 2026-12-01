using UnityEngine;

public class Character : MonoBehaviour
{
    [System.Serializable]
    class Look
    {
        public Sprite front, back, left, right;
        public Sprite[] walkFront, walkBack, walkLeft, walkRight;
    }

    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Player player;
    [SerializeField] Look boy;
    [SerializeField] Look girl;
    [SerializeField] float framesPerSecond = 6f;

    Look look;
    Sprite standing;      // nakatayo
    Sprite[] walking;     // 2 frames ng lakad
    float time;

    void Start()
    {
        look = GameData.Character == 0 ? boy : girl;
        standing = look.front;
        spriteRenderer.sprite = standing;
    }

    void Update()
    {
        Vector3 direction = player.Direction;

        if (direction == Vector3.forward) { standing = look.back; walking = look.walkBack; }
        else if (direction == Vector3.back) { standing = look.front; walking = look.walkFront; }
        else if (direction == Vector3.left) { standing = look.left; walking = look.walkLeft; }
        else if (direction == Vector3.right) { standing = look.right; walking = look.walkRight; }

        if (direction == Vector3.zero || walking == null || walking.Length < 2)
        {
            time = 0f;
            spriteRenderer.sprite = standing;
            return;
        }

        time += Time.deltaTime;
        int step = (int)(time * framesPerSecond) % 4;   // 0, 1, 2, 3, ulit
        spriteRenderer.sprite = step % 2 == 0 ? walking[step / 2] : standing;
    }
}