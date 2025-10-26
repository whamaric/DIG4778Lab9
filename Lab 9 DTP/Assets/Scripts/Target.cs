using UnityEngine;
using System;

public class Target : MonoBehaviour, ISaveable
{
    public int PointValue = 10;
    public float Speed = 2f;
    public float Size = 1f;
    public Color TargetColor = Color.white;

    public TransformSaver transformSaver;

    public static event System.Action<int> OnTargetHit;

    public string UniqueId { get; private set; }

    void Awake()
    {
        // Assign a new ID if not already set (e.g., when spawned)
        if (string.IsNullOrEmpty(UniqueId))
            UniqueId = Guid.NewGuid().ToString();

        // Register with TransformSaver if assigned, otherwise try to find one in the scene
        if (transformSaver == null)
            transformSaver = FindAnyObjectByType<TransformSaver>();
        transformSaver?.Register(this);
    }

    void OnDestroy()
    {
        transformSaver?.Unregister(this);
    }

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

    // ISaveable implementation
    public object CaptureState()
    {
        var movement = GetComponent<TargetMovement>();
        return new SerializableTargetState
        {
            id = UniqueId,
            x = transform.position.x,
            y = transform.position.y,
            z = transform.position.z,
            direction = movement != null ? movement.Direction : -1,
            prefabType = PrefabType,
            pointValue = PointValue,
            speed = Speed,
            size = Size,
            colorR = TargetColor.r,
            colorG = TargetColor.g,
            colorB = TargetColor.b,
            colorA = TargetColor.a
        };
    }

    public void RestoreState(object state)
    {
        var st = Newtonsoft.Json.JsonConvert.DeserializeObject<SerializableTargetState>(state.ToString());
        transform.position = new Vector3(st.x, st.y, st.z);
        UniqueId = st.id;
        PrefabType = st.prefabType;
        PointValue = st.pointValue;
        Speed = st.speed;
        Size = st.size;
        TargetColor = new Color(st.colorR, st.colorG, st.colorB, st.colorA);

        // Apply size, color, and collider settings (copy from Start)
        transform.localScale = Vector3.one * Size;

        var box = GetComponent<BoxCollider>();
        if (box != null)
        {
            box.size = Vector3.one;
            box.center = Vector3.zero;
        }
        var sphere = GetComponent<SphereCollider>();
        if (sphere != null)
        {
            sphere.radius = 0.5f;
            sphere.center = Vector3.zero;
        }
        var renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = TargetColor;
        }

        var movement = GetComponent<TargetMovement>();
        if (movement != null)
        {
            movement.Direction = st.direction;
        }
    }

    [System.Serializable]
    public class SerializableTargetState
    {
        public string id;
        public float x, y, z;
        public int direction;
        public int prefabType;
        public int pointValue;
        public float speed;
        public float size;
        public float colorR, colorG, colorB, colorA;
    }

    public int PrefabType; // Set this in the inspector or when spawning
}