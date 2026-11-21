using System.Collections.Generic;
using UnityEngine;

// Flyweight Factory: creates each grade's look once, then hands out that same look every time.
public class ShapeLookFactory : MonoBehaviour
{
    public Material baseMaterial; // URP Lit material every look is copied from

    [Header("Grade colors")]
    public Color roughColor = new Color(0.45f, 0.45f, 0.45f);  // grey   5-39%
    public Color fineColor = new Color(0.3f, 0.6f, 1f);        // blue   40-69%
    public Color greatColor = new Color(0.7f, 0.4f, 1f);       // purple 70-89%
    public Color perfectColor = new Color(1f, 0.8f, 0.2f);     // gold   90-100%

    private readonly Dictionary<ShapeGrade, ShapeLook> looks = new Dictionary<ShapeGrade, ShapeLook>();

    public ShapeLook GetLook(float perfectness)
    {
        ShapeGrade grade = GradeFor(perfectness);

        ShapeLook look;
        if (looks.TryGetValue(grade, out look)) return look; // already made: reuse it

        look = new ShapeLook(grade, ColorFor(grade), baseMaterial);
        looks.Add(grade, look);
        Debug.Log($"Flyweight: created the {grade} look. Shared looks in memory: {looks.Count}");
        return look;
    }

    void OnDestroy()
    {
        foreach (ShapeLook look in looks.Values) Destroy(look.Material); // runtime materials are not cleaned up automatically
    }

    private static ShapeGrade GradeFor(float perfectness)
    {
        if (perfectness >= 90f) return ShapeGrade.Perfect;
        if (perfectness >= 70f) return ShapeGrade.Great;
        if (perfectness >= 40f) return ShapeGrade.Fine;
        return ShapeGrade.Rough;
    }

    private Color ColorFor(ShapeGrade grade)
    {
        switch (grade)
        {
            case ShapeGrade.Perfect: return perfectColor;
            case ShapeGrade.Great: return greatColor;
            case ShapeGrade.Fine: return fineColor;
            default: return roughColor;
        }
    }
}