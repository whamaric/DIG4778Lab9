using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject fastTargetPrefab;
    public GameObject largeTargetPrefab;

    private TargetBuilder builder;
    private TargetDirector director;

    void Awake()
    {
        builder = new TargetBuilder();
        director = new TargetDirector(builder);
    }

    public void SpawnFastTarget()
    {
        director.ConstructFastTarget(fastTargetPrefab);
        TargetProduct product = builder.GetProduct();

        GameObject targetObj = Instantiate(product.Prefab, spawnPoint.position, Quaternion.identity);
        Target targetComponent = targetObj.GetComponent<Target>();
        if (targetComponent != null)
        {
            targetComponent.PointValue = product.PointValue;
            targetComponent.Speed = product.Speed;
            targetComponent.Size = product.Size;
            targetComponent.TargetColor = product.Color;
            targetComponent.PrefabType = 0; // Fast target
        }
    }

    public void SpawnLargeTarget()
    {
        director.ConstructLargeTarget(largeTargetPrefab);
        TargetProduct product = builder.GetProduct();

        GameObject targetObj = Instantiate(product.Prefab, spawnPoint.position, Quaternion.identity);
        Target targetComponent = targetObj.GetComponent<Target>();
        if (targetComponent != null)
        {
            targetComponent.PointValue = product.PointValue;
            targetComponent.Speed = product.Speed;
            targetComponent.Size = product.Size;
            targetComponent.TargetColor = product.Color;
            targetComponent.PrefabType = 1; // Large target
        }
    }
}