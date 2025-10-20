using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float screenPadding = 0.5f;
    public BulletPool bulletPool;
    public Transform firePoint;

    private float moveInput;

    void Update()
    {
        // Get left/right movement from the new Input System
        moveInput = Keyboard.current.leftArrowKey.isPressed ? -1f :
                    Keyboard.current.rightArrowKey.isPressed ? 1f : 0f;

        Vector3 newPos = transform.position + Vector3.right * moveInput * speed * Time.deltaTime;

        // Restrict movement within camera bounds
        float halfWidth = GetComponent<SpriteRenderer>().bounds.extents.x;
        float minX = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + halfWidth + screenPadding;
        float maxX = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - halfWidth - screenPadding;
        newPos.x = Mathf.Clamp(newPos.x, minX, maxX);

        transform.position = newPos;

        // Shoot
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GameObject bullet = bulletPool.GetBullet();
            if (bullet != null)
            {
                bullet.transform.position = firePoint.position;
                bullet.transform.rotation = firePoint.rotation;
            }
        }
    }
}
