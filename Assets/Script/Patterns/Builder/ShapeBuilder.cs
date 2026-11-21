using UnityEngine;

public class ShapeBuilder
{
    // Settings collected before Build(). These defaults are used if a step is skipped.
    private ShapeType type = ShapeType.Square;
    private float perfectness = 50f;

    public ShapeBuilder OfType(ShapeType shapeType)
    {
        type = shapeType;
        return this;
    }

    public ShapeBuilder WithPerfectness(float percent)
    {
        perfectness = Mathf.Clamp(Mathf.Round(percent), 1f, 100f); // whole numbers make the mental math easier
        return this;
    }

    public ShapeBuilder WithRandomPerfectness(float min, float max)
    {
        return WithPerfectness(Random.Range(min, max));
    }

    // The final step: actually create the GameObject.
    public ShapeItem Build()
    {
        ShapeLook look = GameManager.Instance.ShapeLooks.GetLook(perfectness); // Flyweight: shared look

        GameObject shapeObject = GameObject.CreatePrimitive(GetPrimitive(type));
        shapeObject.name = $"{type} [{perfectness}%]";
        shapeObject.GetComponent<Renderer>().sharedMaterial = look.Material; // shared, not copied
        shapeObject.transform.localScale = GetImperfectScale();

        ShapeItem item = shapeObject.AddComponent<ShapeItem>();
        item.Initialize(type, perfectness, look);
        return item;
    }

    private static PrimitiveType GetPrimitive(ShapeType shapeType)
    {
        switch (shapeType)
        {
            case ShapeType.Circle: return PrimitiveType.Sphere;
            default: return PrimitiveType.Cube; // Square (and Triangle, stretched below)
        }
    }

    // Less perfect = more squashed. This size is unique to each shape (extrinsic state).
    private Vector3 GetImperfectScale()
    {
        float maxDistortion = 0.6f * (1f - perfectness / 100f);
        Vector3 scale = new Vector3(
            1f + Random.Range(-maxDistortion, maxDistortion),
            1f + Random.Range(-maxDistortion, maxDistortion),
            1f + Random.Range(-maxDistortion, maxDistortion));

        if (type == ShapeType.Triangle) scale.x *= 1.8f;

        return scale * 0.8f;
    }
}