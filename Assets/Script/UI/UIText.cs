using TMPro;
using UnityEngine;

// Add this to any TextMeshPro text and pick what it should show. It updates itself every frame.
[RequireComponent(typeof(TMP_Text))]
public class UIText : MonoBehaviour
{
    public UITextType show;

    private TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        text.text = BuildText(gm);
    }

    private string BuildText(GameManager gm)
    {
        switch (show)
        {
            case UITextType.Time: return gm.Clock.ClockText();
            case UITextType.CheckInventoryLabel: return gm.cameraController.IsLookingAtInventory ? "Back to Store" : "Check Inventory";
            case UITextType.Market: return MarketText(gm);
            case UITextType.Hexagon: return HexagonText(gm);
            case UITextType.Reveal: return gm.panels.RevealMessage;
            case UITextType.Haggle: return HaggleText(gm.Haggle, gm.Wallet.Money);
            case UITextType.AcceptLabel: return AcceptLabel(gm.Haggle);
            case UITextType.HaggleLabel: return HaggleLabel(gm.Haggle);
            case UITextType.Report: return ReportText(gm);
            case UITextType.PopupMessage: return gm.panels.PopupMessage;
            default: return "";
        }
    }

    private static string MarketText(GameManager gm)
    {
        if (gm.Difficulty == null) return "";
        string prices = "";
        foreach (ShapeDefinition shape in gm.Market.shapes)
        {
            prices += $"100% {shape.displayName}: <b>${gm.Market.GetPrice(shape):0}</b>\n";
        }

        return $"<b>MARKET - DAY {gm.Progress.Day}</b> ({gm.Difficulty.Name})\n\n" +
               prices + "\n" +
               "A shape is worth its perfectness % of its price (a 58% shape = 58% of the price).\n" +
               "Remember it! Prices are hidden once the store opens.\n\n" +
               $"Today's quota: <b>${gm.Progress.Quota:0}</b> in sales";
    }

    private static string HexagonText(GameManager gm)
    {
        return "<b>HEXAGONS</b>\n\n" +
               "Each hexagon holds one random shape, anywhere from 5% to 100% perfect. " +
               "Crack one open to see what's inside.\n\n" +
               $"Price: <b>${gm.Market.HexagonCost:0}</b>\n" +
               $"You have: <b>{gm.Hexagons.Owned}</b>\n" +
               $"Money: ${gm.Wallet.Money:0}";
    }

    private static string HaggleText(HaggleSystem haggle, float money)
    {
        if (!haggle.IsOpen) return "";

        Customer customer = haggle.Customer;
        bool buying = customer.Intent == VisitIntent.Buy;

        string what;
        if (buying)
        {
            ShapeItem shape = customer.WantedShape;
            string shapeText = shape != null ? $"{shape.Perfectness}% {shape.Definition.displayName}" : "shape (it's gone!)";
            what = $"{customer.Profile.Label} customer wants to <b>BUY</b> your {shapeText}.";
        }
        else
        {
            ShapeItem shape = customer.ShapeForSale;
            what = $"{customer.Profile.Label} customer wants to <b>SELL</b> you a {shape.Perfectness}% {shape.Definition.displayName}.";
        }

        return $"{what}\n\n\"{haggle.Reply}\"\n\n" +
               $"{(buying ? "Offer" : "Asking")}: <b>${customer.CurrentPrice:0}</b>     (your money: ${money:0})";
    }

    private static string AcceptLabel(HaggleSystem haggle)
    {
        if (!haggle.IsOpen) return "";

        string reason;
        if (!haggle.CanAccept(out reason)) return reason; // e.g. "Not enough money"

        Customer customer = haggle.Customer;
        return customer.Intent == VisitIntent.Buy
            ? $"Sell for ${customer.CurrentPrice:0}"
            : $"Buy for ${customer.CurrentPrice:0}";
    }

    private static string HaggleLabel(HaggleSystem haggle)
    {
        if (!haggle.IsOpen) return "";
        Customer c = haggle.Customer;
        return $"{(c.Intent == VisitIntent.Buy ? "Ask for more" : "Ask for less")} ({c.HaggleTriesLeft})";
    }

    private static string ReportText(GameManager gm)
    {
        DayProgress progress = gm.Progress;
        DayStats s = progress.Stats;
        return $"<b>DAY {progress.Day} - 6:00 PM, STORE CLOSED</b>\n" +
               (progress.PassedQuota ? "<b>QUOTA MET!</b>" : "<b>QUOTA MISSED - you're out of business.</b>") + "\n\n" +
               $"Sales: ${s.salesRevenue:0} / quota ${progress.Quota:0}\n" +
               $"Shapes sold: {s.shapesSold}\n" +
               $"Shapes bought: {s.shapesBought}   Hexagons bought: {s.hexagonsBought}   (spent ${s.moneySpent:0})\n" +
               $"Shapes stolen: {s.shapesStolen}   (worth ${s.valueLostToThieves:0})\n" +
               $"Thieves caught: {s.thievesCaught}\n" +
               $"Lost by overpaying customers: ${s.lossFromOverpaying:0}\n" +
               $"Lost by underselling your shapes: ${s.lossFromUnderselling:0}\n" +
               $"Money now: ${gm.Wallet.Money:0}";
    }
}