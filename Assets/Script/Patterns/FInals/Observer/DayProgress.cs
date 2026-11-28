using UnityEngine;

// Day number, quota and the day's stats. MVVM Model for the day HUD.
public class DayProgress : MonoBehaviour
{
    [SerializeField] private int day;
    [SerializeField] private float quota;
    [SerializeField] private DayStats stats = new DayStats();

    public int Day => day;
    public float Quota => quota;
    public float Sales => stats.salesRevenue;
    public bool PassedQuota => stats.salesRevenue >= quota;
    public DayStats Stats => stats; // read by the report

    public event System.Action DayStarted;
    public event System.Action SalesChanged;

    // Quota = today's price x difficulty factor, growing by a % each day (compounding).
    public void BeginDay(int dayNumber, float price, IDifficultyStrategy difficulty)
    {
        day = dayNumber;
        stats = new DayStats();

        float growth = Mathf.Pow(1f + difficulty.QuotaGrowthPerDay, day - 1);
        quota = Mathf.Round(price * difficulty.QuotaFactor * growth);

        DayStarted?.Invoke();
    }

    public void RecordSale(float price, float trueValue)
    {
        stats.salesRevenue += price;
        stats.shapesSold++;
        stats.lossFromUnderselling += Mathf.Max(0f, trueValue - price);
        SalesChanged?.Invoke();
    }

    public void RecordPurchase(float price, float trueValue)
    {
        stats.moneySpent += price;
        stats.shapesBought++;
        stats.lossFromOverpaying += Mathf.Max(0f, price - trueValue);
    }

    public void RecordHexagonBought(float cost)
    {
        stats.moneySpent += cost;
        stats.hexagonsBought++;
    }

    public void RecordTheft(float value)
    {
        stats.shapesStolen++;
        stats.valueLostToThieves += value;
    }

    // Observer: counts catches by listening to the thief instead of being called by it.
    void OnEnable() { Thief.ThiefCaught += OnThiefCaught; }
    void OnDisable() { Thief.ThiefCaught -= OnThiefCaught; }

    private void OnThiefCaught(Thief thief)
    {
        stats.thievesCaught++;
    }
}