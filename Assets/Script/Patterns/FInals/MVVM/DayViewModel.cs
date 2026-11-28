// MVVM ViewModel: turns DayProgress into the day counter and quota text.
public class DayViewModel
{
    public event System.Action<string> DayTextChanged;
    public event System.Action<string, bool> QuotaTextChanged; // text, true when the quota is met

    private readonly DayProgress progress;

    public DayViewModel(DayProgress progress)
    {
        this.progress = progress;
        progress.DayStarted += OnDayStarted;
        progress.SalesChanged += OnSalesChanged;
    }

    // Unsubscribes from the Model when the View is destroyed.
    public void StopListening()
    {
        progress.DayStarted -= OnDayStarted;
        progress.SalesChanged -= OnSalesChanged;
    }

    private void OnDayStarted()
    {
        DayTextChanged?.Invoke($"Day {progress.Day}");
        OnSalesChanged();
    }

    private void OnSalesChanged()
    {
        QuotaTextChanged?.Invoke($"Sales: ${progress.Sales:0} / ${progress.Quota:0}", progress.PassedQuota);
    }
}