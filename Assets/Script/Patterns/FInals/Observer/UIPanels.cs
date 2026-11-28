using UnityEngine;

// Which menu panels are open, plus the reveal and popup messages. Put it on the Canvas.
public class UIPanels : MonoBehaviour
{
    private bool marketOpen;
    private bool hexagonOpen;
    private bool revealOpen;
    private float popupHideTime;

    public bool MarketOpen => marketOpen;
    public bool HexagonOpen => hexagonOpen;
    public bool RevealOpen => revealOpen;
    public bool PopupVisible => Time.time < popupHideTime;
    public string RevealMessage { get; private set; } = "";
    public string PopupMessage { get; private set; } = "";

    // A menu panel is open = not watching the store. Thieves' window.
    public bool IsMenuOpen => marketOpen || hexagonOpen || revealOpen;

    // Observer: shows the catch popup when any thief is caught.
    void OnEnable() { Thief.ThiefCaught += OnThiefCaught; }
    void OnDisable() { Thief.ThiefCaught -= OnThiefCaught; }

    private void OnThiefCaught(Thief thief) { ShowMessage("Thief caught! Shape recovered."); }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // Menus close automatically when they no longer make sense.
        if (gm.Phase != GamePhase.Preparation) marketOpen = false;
        if (!gm.ShopIsActive) { hexagonOpen = false; revealOpen = false; }
    }

    public void ToggleMarket() { bool was = marketOpen; CloseMenus(); marketOpen = !was; }
    public void ToggleHexagonTab() { bool was = hexagonOpen; CloseMenus(); hexagonOpen = !was; }

    public void ShowReveal(string message)
    {
        RevealMessage = message;
        revealOpen = true;
    }

    // Any "Close" / "OK" button on the Market, Hexagon or Reveal panel
    public void CloseMenus()
    {
        marketOpen = false;
        hexagonOpen = false;
        revealOpen = false;
    }

    public void CloseReveal() { revealOpen = false; }

    public void ShowMessage(string message, float seconds = 2.5f)
    {
        PopupMessage = message;
        popupHideTime = Time.time + seconds;
    }
}