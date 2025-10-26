using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    public float rowDropDistance = 0.5f;
    private int direction = -1; // -1 = left, 1 = right

    private float minX, maxX, minY;
    private Target targetComponent;

    void Start()
    {
        // Get the Target component
        targetComponent = GetComponent<Target>();

        // Get screen bounds in world coordinates
        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, Mathf.Abs(Camera.main.transform.position.z)));
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, Mathf.Abs(Camera.main.transform.position.z)));
        Vector3 bottomEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, Mathf.Abs(Camera.main.transform.position.z)));

        minX = leftEdge.x;
        maxX = rightEdge.x;
        minY = bottomEdge.y;
    }

    void Update()
    {
        float speed = targetComponent != null ? targetComponent.Speed : 2f;

        // Move horizontally
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        // Check for edge and move down a row if needed
        if ((direction == -1 && transform.position.x <= minX) ||
            (direction == 1 && transform.position.x >= maxX))
        {
            // Clamp to edge
            float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
            transform.position = new Vector3(clampedX, transform.position.y - rowDropDistance, transform.position.z);
            direction *= -1; // Reverse direction
        }

        // Destroy if out of vertical bounds (below screen)
        if (transform.position.y < minY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

    public int Direction
    {
        get => direction;
        set => direction = value;
    }
}
