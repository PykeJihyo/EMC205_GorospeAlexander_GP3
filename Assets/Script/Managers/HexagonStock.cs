using UnityEngine;

// Unopened hexagons: buy them with money, crack them open for a random shape.
public class HexagonStock : MonoBehaviour
{
    public int freeHexagonsAtStart = 3;

    [SerializeField] private int owned;

    public int Owned => owned;

    public bool CanBuy
    {
        get
        {
            GameManager gm = GameManager.Instance;
            return gm.ShopIsActive && gm.Wallet.CanAfford(gm.Market.HexagonCost);
        }
    }

    public bool CanOpen
    {
        get
        {
            GameManager gm = GameManager.Instance;
            return gm.ShopIsActive && owned > 0 && gm.inventory.HasFreeSlot;
        }
    }

    public void ResetStock()
    {
        owned = freeHexagonsAtStart;
    }

    public void Buy()
    {
        if (!CanBuy) return;

        GameManager gm = GameManager.Instance;
        float cost = gm.Market.HexagonCost;
        gm.Wallet.TrySpend(cost);
        gm.Progress.RecordHexagonBought(cost);
        owned++;
    }

    // Returns the new shape, or null if it can't be opened.
    public ShapeItem Open()
    {
        if (!CanOpen) return null;

        owned--;
        ShapeItem shape = ShapeDirector.CrackHexagon(); // Builder pattern
        GameManager.Instance.inventory.TryAdd(shape);   // goes to the Inventory Table
        return shape;
    }
}