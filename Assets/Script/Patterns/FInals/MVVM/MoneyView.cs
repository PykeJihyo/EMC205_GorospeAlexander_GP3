using TMPro;
using UnityEngine;

// MVVM View: the money text. Flashes green when you earn, red when you spend.
public class MoneyView : MonoBehaviour
{
    public TMP_Text moneyText;
    public Color gainColor = Color.green;
    public Color lossColor = Color.red;
    public float popScale = 1.3f;   // text size on a change
    public float settleSpeed = 4f;  // how fast it returns to normal

    private MoneyViewModel viewModel;
    private Color normalColor;

    void Start()
    {
        normalColor = moneyText.color;
        viewModel = new MoneyViewModel(GameManager.Instance.Wallet);
        viewModel.MoneyTextChanged += ShowMoney;
    }

    void OnDestroy()
    {
        if (viewModel == null) return;
        viewModel.MoneyTextChanged -= ShowMoney;
        viewModel.StopListening();
    }

    void Update()
    {
        float t = settleSpeed * Time.deltaTime;
        moneyText.color = Color.Lerp(moneyText.color, normalColor, t);
        moneyText.transform.localScale = Vector3.Lerp(moneyText.transform.localScale, Vector3.one, t);
    }

    private void ShowMoney(string text, float change)
    {
        moneyText.text = text;
        if (change == 0f) return; // reset: no flash

        moneyText.color = change > 0f ? gainColor : lossColor;
        moneyText.transform.localScale = Vector3.one * popScale;
    }
}