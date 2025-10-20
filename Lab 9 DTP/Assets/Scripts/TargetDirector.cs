using UnityEngine;

public class TargetDirector
{
    private ITargetBuilder _builder;

    public TargetDirector(ITargetBuilder builder)
    {
        _builder = builder;
    }

    public void ConstructFastTarget(GameObject prefab)
    {
        _builder.SetSpeed(5f);
        _builder.SetSize(1f);
        _builder.SetPointValue(100);
        _builder.SetColor(Color.red);
        _builder.SetPrefab(prefab);
    }

    public void ConstructLargeTarget(GameObject prefab)
    {
        _builder.SetSpeed(1.95f);
        _builder.SetSize(1.75f);
        _builder.SetPointValue(50);
        _builder.SetColor(Color.blue);
        _builder.SetPrefab(prefab);
    }
}
