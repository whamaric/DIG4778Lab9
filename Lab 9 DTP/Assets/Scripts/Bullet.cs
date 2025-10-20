using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    [HideInInspector] public BulletPool pool; // Reference to the pool

    void Update()
    {
        // Move bullet upward
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        // Check if bullet is out of camera bounds (top of the screen)
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
        if (viewportPos.y > 1 || viewportPos.y < 0)
        {
            DisableBullet();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target"))
        {
            // Optionally notify target of hit here
            DisableBullet();
        }
    }

    void DisableBullet()
    {
        if (pool != null)
        {
            pool.ReturnBullet(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
