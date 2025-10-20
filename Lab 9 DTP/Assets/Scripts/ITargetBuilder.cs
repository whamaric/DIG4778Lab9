using UnityEngine;

public interface ITargetBuilder
{
    void Reset();
    void SetSpeed(float speed);
    void SetSize(float size);
    void SetPointValue(int points);
    void SetColor(Color color);
    void SetPrefab(GameObject prefab);
    TargetProduct GetProduct();
}
