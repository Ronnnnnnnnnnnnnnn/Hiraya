using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    [SerializeField] float speed = 4f;
    Rigidbody body;
    Vector3 buttonDirection;

    public Vector3 Direction { get; private set; }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
    }

    void Update()
    {
        Direction = buttonDirection;
        Keyboard key = Keyboard.current;
        if (key == null) return;
        if (key.upArrowKey.isPressed) Direction = Vector3.forward;
        else if (key.downArrowKey.isPressed) Direction = Vector3.back;
        else if (key.leftArrowKey.isPressed) Direction = Vector3.left;
        else if (key.rightArrowKey.isPressed) Direction = Vector3.right;
    }

    void FixedUpdate()
    {
        Vector3 move = Direction * speed;
        move.y = body.linearVelocity.y;
        body.linearVelocity = move;
    }

    public void Move(Vector3 newDirection) => buttonDirection = newDirection;
}