using UnityEngine;
using UnityEngine.InputSystem;

public class MoveNoPhysics : MonoBehaviour
{
    [SerializeField] float speed = 5f;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveX = 0f;
        float moveY = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  moveX = -1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveX =  1f;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)    moveY =  1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)  moveY = -1f;

        Vector3 direction = new Vector3(moveX, moveY, 0f);
        transform.position += direction * speed * Time.deltaTime;
    }
}