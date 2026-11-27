using UnityEngine;

// Today's prices and the shapes sold in this build. A shape's true value = its price x perfectness.
public class Market : MonoBehaviour
{
    [Header("Shapes in this build")]
    public ShapeDefinition[] shapes; // add new ShapeDefinition assets here

    [Header("Prices")]
    public float basePrice = 100f;   // price of a 100% shape with a multiplier of 1
    [Tooltip("Each day the price is base price x a random number in this range.")]
    public Vector2 dailyPriceSwing = new Vector2(0.8f, 1.3f);
    [Tooltip("Hexagon price as a % of today's price. 0.35 leaves room for profit.")]
    public float hexagonCostPercent = 0.35f;

    [SerializeField] private float priceToday;

    public float PriceToday => priceToday;
    public float HexagonCost => Mathf.Round(priceToday * hexagonCostPercent);

    public void RollPrice()
    {
        float swing = Random.Range(dailyPriceSwing.x, dailyPriceSwing.y);
        priceToday = Mathf.Round(basePrice * swing);
    }

    // Price of a 100% perfect shape of this kind today.
    public float GetPrice(ShapeDefinition shape)
    {
        return Mathf.Round(priceToday * shape.priceMultiplier);
    }

    public ShapeDefinition RandomShape()
    {
        return shapes[Random.Range(0, shapes.Length)];
    }
}