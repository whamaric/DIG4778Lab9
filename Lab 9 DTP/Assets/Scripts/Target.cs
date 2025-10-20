using UnityEngine;

public class Target : MonoBehaviour
{
    public int PointValue = 10;
    public float Speed = 2f;
    public float Size = 1f;
    public Color TargetColor = Color.white;

    public static event System.Action<int> OnTargetHit;

    void Start()
    {
        // Apply size
        transform.localScale = Vector3.one * Size;

        // Adjust BoxCollider size if present
        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            box.size = Vector3.one; // Default size, will be scaled by transform.localScale
            box.center = Vector3.zero;
        }

        // Adjust SphereCollider size if present
        var sphere = GetComponent<SphereCollider>();
        if (sphere != null)
        {
            sphere.radius = 0.5f; // Default radius, will be scaled by transform.localScale
            sphere.center = Vector3.zero;
        }

        // Apply color if a Renderer is present
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = TargetColor;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            OnTargetHit?.Invoke(PointValue);
            Destroy(gameObject);
        }
    }
}