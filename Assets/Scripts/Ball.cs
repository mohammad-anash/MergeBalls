using UnityEngine;
using UnityEngine.InputSystem;


public class Ball : MonoBehaviour
{
    private float minX = -7.5f;
    private float maxX = 7.5f;
    private float yPos = 4.1f;

    void Update()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(
            new Vector3(mouseScreenPos.x, mouseScreenPos.y, -Camera.main.transform.position.z)
        );
        float clampedX = Mathf.Clamp(worldPos.x, minX, maxX);

        transform.position = new Vector3(clampedX, yPos, 0);
    }
}