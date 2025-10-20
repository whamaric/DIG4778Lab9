using UnityEngine;

public class TargetBuilder : ITargetBuilder
{
    private TargetProduct _product = new();

    public void Reset()
    {
        _product = new TargetProduct();
    }

    public void SetSpeed(float speed)
    {
        _product.Speed = speed;
    }

    public void SetSize(float size)
    {
        _product.Size = size;
    }

    public void SetPointValue(int points)
    {
        _product.PointValue = points;
    }

    public void SetColor(Color color)
    {
        _product.Color = color;
    }

    public void SetPrefab(GameObject prefab)
    {
        _product.Prefab = prefab;
    }

    public TargetProduct GetProduct()
    {
        TargetProduct result = _product;
        Reset();
        return result;
    }
}