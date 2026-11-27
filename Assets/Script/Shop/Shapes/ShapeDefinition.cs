using UnityEngine;

// One kind of shape. To add a new shape: Create > Shape Shop > Shape Definition, then add it to the Market's list.
[CreateAssetMenu(menuName = "Shape Shop/Shape Definition", fileName = "New Shape")]
public class ShapeDefinition : ScriptableObject
{
    public string displayName = "Square";
    public PrimitiveType primitive = PrimitiveType.Cube; // 3D model Unity creates for it
    public Vector3 baseScale = Vector3.one;               // e.g. (1.8, 1, 1) for a rectangle
    public float priceMultiplier = 1f;                     // 1.5 = worth 1.5x a Square
}