using UnityEngine;

// Report panel buttons: Next Day, Restart, Change Difficulty.
public class DayReportButtons : MonoBehaviour
{
    public void NextDay() { GameManager.Instance.GoToNextDay(); }
    public void RestartFromDay1() { GameManager.Instance.RestartSameDifficulty(); }
    public void ChangeDifficulty() { GameManager.Instance.ReturnToTitle(); }
}