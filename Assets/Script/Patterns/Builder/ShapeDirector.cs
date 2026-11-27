// Knows the recipes (which builder steps to call) for the two places shapes come from.
public static class ShapeDirector
{
    // Cracking a hexagon: a random shape from the Market's list, any perfectness from 5% to 100%.
    public static ShapeItem CrackHexagon()
    {
        return new ShapeBuilder()
            .OfShape(GameManager.Instance.Market.RandomShape())
            .WithRandomPerfectness(5f, 100f)
            .Build();
    }

    // A shape a customer brings to sell. Its quality depends on their class.
    public static ShapeItem BuildShapeForCustomer(CustomerProfile profile)
    {
        return new ShapeBuilder()
            .OfShape(GameManager.Instance.Market.RandomShape())
            .WithPerfectness(profile.RollSellPerfectness())
            .Build();
    }
}