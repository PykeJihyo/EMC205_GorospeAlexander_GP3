// MVVM ViewModel: turns the Wallet's money into HUD text.
public class MoneyViewModel
{
    public event System.Action<string, float> MoneyTextChanged; // text, amount gained (+) or spent (-)

    private readonly Wallet wallet;

    public MoneyViewModel(Wallet wallet)
    {
        this.wallet = wallet;
        wallet.MoneyChanged += OnMoneyChanged;
    }

    // Unsubscribes from the Model when the View is destroyed.
    public void StopListening()
    {
        wallet.MoneyChanged -= OnMoneyChanged;
    }

    private void OnMoneyChanged(float change)
    {
        MoneyTextChanged?.Invoke($"Money: ${wallet.Money:0}", change);
    }
}