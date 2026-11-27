using UnityEngine;

// Add this to a panel or button and pick when it should show.
[RequireComponent(typeof(CanvasGroup))]
public class UIShowWhen : MonoBehaviour
{
    public UIShowCondition showWhen;

    private CanvasGroup group;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        bool visible = IsVisible(gm);
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible; // hidden panels don't block your clicks
    }

    private bool IsVisible(GameManager gm)
    {
        UIPanels panels = gm.panels;
        bool report = gm.Phase == GamePhase.DayReport;

        switch (showWhen)
        {
            case UIShowCondition.TitleScreen: return gm.Phase == GamePhase.ChooseDifficulty;
            case UIShowCondition.DuringDay: return gm.ShopIsActive;
            case UIShowCondition.BeforeStoreOpens: return gm.Phase == GamePhase.Preparation;
            case UIShowCondition.MarketPanel: return panels.MarketOpen;
            case UIShowCondition.HexagonPanel: return panels.HexagonOpen;
            case UIShowCondition.RevealPanel: return panels.RevealOpen;
            case UIShowCondition.HagglePanel: return gm.Phase == GamePhase.ShopOpen && gm.Haggle.IsOpen;
            case UIShowCondition.Report: return report;
            case UIShowCondition.ReportPassed: return report && gm.Progress.PassedQuota;
            case UIShowCondition.ReportFailed: return report && !gm.Progress.PassedQuota;
            case UIShowCondition.PopupMessage: return panels.PopupVisible;
            default: return true; // nothing picked yet: stay visible so you notice
        }
    }
}