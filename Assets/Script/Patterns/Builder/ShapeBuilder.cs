using UnityEngine;

// Builds a shape step by step. Build() creates the GameObject.
public class ShapeBuilder
{
    private ShapeDefinition shape;
    private float perfectness = 50f; // used if no perfectness step is called

    public ShapeBuilder OfShape(ShapeDefinition definition)
    {
        shape = definition;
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

    public ShapeItem Build()
    {
        ShapeLook look = GameManager.Instance.ShapeLooks.GetLook(perfectness); // Flyweight: shared look

        GameObject shapeObject = GameObject.CreatePrimitive(shape.primitive);
        shapeObject.name = $"{shape.displayName} [{perfectness}%]";
        shapeObject.GetComponent<Renderer>().sharedMaterial = look.Material; // shared, not copied
        shapeObject.transform.localScale = Vector3.Scale(shape.baseScale, GetImperfectScale());

        ShapeItem item = shapeObject.AddComponent<ShapeItem>();
        item.Initialize(shape, perfectness, look);
        return item;
    }

    // Less perfect = more squashed. This size is unique to each shape (extrinsic state).
    private Vector3 GetImperfectScale()
    {
        float maxDistortion = 0.6f * (1f - perfectness / 100f);
        Vector3 scale = new Vector3(
            1f + Random.Range(-maxDistortion, maxDistortion),
            1f + Random.Range(-maxDistortion, maxDistortion),
            1f + Random.Range(-maxDistortion, maxDistortion));

        return scale * 0.8f;
    }
}