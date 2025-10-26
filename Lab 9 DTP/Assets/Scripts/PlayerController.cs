using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class PlayerController : MonoBehaviour, ISaveable
{
    public float speed = 5f;
    public float screenPadding = 0.5f;
    public BulletPool bulletPool;
    public Transform firePoint;
    public TransformSaver transformSaver;
    public ScoreManager scoreManager;

    private float moveInput;

    void Awake()
    {
        // Register with TransformSaver
        if (transformSaver != null)
            transformSaver.Register(this);
    }

    void OnDestroy()
    {
        if (transformSaver != null)
            transformSaver.Unregister(this);
    }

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

        // Save
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            transformSaver?.SavePositions();
            SaveScore();
            Debug.Log("Game Saved");
        }

        // Load
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            transformSaver?.LoadPositions();
            LoadScore();
            Debug.Log("Game Loaded");
        }
    }

    // ISaveable implementation
    public object CaptureState()
    {
        return new SerializableTransform { x = transform.position.x, y = transform.position.y, z = transform.position.z };
    }

    public void RestoreState(object state)
    {
        var st = Newtonsoft.Json.JsonConvert.DeserializeObject<SerializableTransform>(state.ToString());
        transform.position = new Vector3(st.x, st.y, st.z);
    }

    // Score save/load
    private string ScorePath => Path.Combine(Application.persistentDataPath, "score.dat");

    private void SaveScore()
    {
        if (scoreManager == null) return;
        using (var fs = new FileStream(ScorePath, FileMode.Create))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write(scoreManager.Score);
        }
    }

    private void LoadScore()
    {
        if (scoreManager == null) return;
        if (!File.Exists(ScorePath)) return;
        using (var fs = new FileStream(ScorePath, FileMode.Open))
        using (var br = new BinaryReader(fs))
        {
            scoreManager.SetScore(br.ReadInt32());
        }
    }

    [System.Serializable]
    public class SerializableTransform
    {
        public float x, y, z;
    }
}
