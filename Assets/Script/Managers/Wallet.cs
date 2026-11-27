using UnityEngine;

// The player's money. MVVM Model for the money HUD.
public class Wallet : MonoBehaviour
{
    [SerializeField] private float money;

    public float Money => money;
    public event System.Action<float> MoneyChanged; // amount gained (+) or spent (-), 0 = reset

    public bool CanAfford(float amount) => money >= amount;

    public void ResetTo(float amount)
    {
        money = amount;
        MoneyChanged?.Invoke(0f);
    }

    public void Add(float amount)
    {
        money += amount;
        MoneyChanged?.Invoke(amount);
    }

    public bool TrySpend(float amount)
    {
        if (!CanAfford(amount)) return false;
        money -= amount;
        MoneyChanged?.Invoke(-amount);
        return true;
    }
}