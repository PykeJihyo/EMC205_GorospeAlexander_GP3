using TMPro;
using UnityEngine;

// MVVM View: the day counter and the sales / quota text. Quota turns gold once met.
public class DayView : MonoBehaviour
{
    public TMP_Text dayText;
    public TMP_Text quotaText;
    public Color quotaMetColor = new Color(1f, 0.8f, 0.2f); // gold

    private DayViewModel viewModel;
    private Color normalColor;

    void Start()
    {
        normalColor = quotaText.color;
        viewModel = new DayViewModel(GameManager.Instance.Progress);
        viewModel.DayTextChanged += ShowDay;
        viewModel.QuotaTextChanged += ShowQuota;
    }

    void OnDestroy()
    {
        if (viewModel == null) return;
        viewModel.DayTextChanged -= ShowDay;
        viewModel.QuotaTextChanged -= ShowQuota;
        viewModel.StopListening();
    }

    private void ShowDay(string text)
    {
        dayText.text = text;
    }

    private void ShowQuota(string text, bool quotaMet)
    {
        quotaText.text = text;
        quotaText.color = quotaMet ? quotaMetColor : normalColor;
    }
}