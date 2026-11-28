using UnityEngine;

// The 12 PM - 6 PM shop clock. Fires ClosingTime when the day ends.
public class DayClock : MonoBehaviour
{
    public int openHour = 12;  // 12 PM
    public int closeHour = 18; // 6 PM
    [Tooltip("Real seconds per in-game hour. 20 = a 2-minute shop day.")]
    public float realSecondsPerGameHour = 20f;

    [SerializeField] private float currentHour;
    private bool isRunning;

    public float CurrentHour => currentHour;
    public event System.Action ClosingTime;

    public void ResetToOpening()
    {
        currentHour = openHour;
        isRunning = false;
    }

    public void StartRunning() { isRunning = true; }
    public void Stop() { isRunning = false; }

    void Update()
    {
        if (!isRunning) return;

        currentHour += Time.deltaTime / realSecondsPerGameHour;
        if (currentHour < closeHour) return;

        currentHour = closeHour;
        isRunning = false;
        ClosingTime?.Invoke();
    }

    // 14.5 -> "2:30 PM"
    public string ClockText()
    {
        int h = Mathf.FloorToInt(currentHour);
        int m = Mathf.FloorToInt((currentHour - h) * 60f);
        int h12 = h % 12 == 0 ? 12 : h % 12;
        return $"{h12}:{m:00} {(h >= 12 ? "PM" : "AM")}";
    }
}