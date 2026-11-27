using UnityEngine;

// HUD buttons: Open Market, Hexagon Tab, Check Inventory, Open Store.
public class HudButtons : MonoBehaviour
{
    public void ToggleMarket() { GameManager.Instance.panels.ToggleMarket(); }
    public void ToggleHexagonTab() { GameManager.Instance.panels.ToggleHexagonTab(); }

    public void CheckInventory()
    {
        GameManager gm = GameManager.Instance;
        if (!gm.Haggle.IsOpen) gm.cameraController.ToggleView(); // can't walk away mid-deal
    }

    public void OpenStore()
    {
        GameManager gm = GameManager.Instance;
        gm.panels.CloseMenus();
        gm.OpenShop();
    }
}