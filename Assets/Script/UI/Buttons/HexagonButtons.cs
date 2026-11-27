using UnityEngine;

// Hexagon panel buttons: Buy and Open.
public class HexagonButtons : MonoBehaviour
{
    public void BuyHexagon() { GameManager.Instance.Hexagons.Buy(); }

    public void OpenHexagon()
    {
        GameManager gm = GameManager.Instance;
        ShapeItem shape = gm.Hexagons.Open();
        if (shape == null)
        {
            gm.panels.ShowMessage("Can't open: no hexagons left, or both tables are full.");
            return;
        }

        gm.panels.ShowReveal(
            $"You cracked open a hexagon and got a\n<b>{shape.Look.Grade} {shape.Perfectness}% {shape.Definition.displayName}!</b>\n\n" +
            "It's on your Inventory Table.");
    }
}