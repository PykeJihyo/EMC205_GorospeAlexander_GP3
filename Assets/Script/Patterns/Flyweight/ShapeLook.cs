using UnityEngine;

// Flyweight: the look shared by every shape of the same grade.
public class ShapeLook
{
    public ShapeGrade Grade { get; }
    public Color Color { get; }
    public Material Material { get; }

    public ShapeLook(ShapeGrade grade, Color color, Material baseMaterial)
    {
        Grade = grade;
        Color = color;

        Material = new Material(baseMaterial); // created once per grade, shared by every shape of that grade
        if (Material.HasProperty("_BaseColor")) Material.SetColor("_BaseColor", color); // URP Lit
        if (Material.HasProperty("_Color")) Material.SetColor("_Color", color);         // Built-in Standard
    }
}