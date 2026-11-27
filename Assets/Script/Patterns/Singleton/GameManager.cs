using UnityEngine;
using UnityEngine.UIElements;

// Singleton. Runs the game flow (start, open, close, next day) and gives access to the shop's parts.
[DefaultExecutionOrder(-100)] // runs its Awake before every other script
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene references")]
    public ShopLayout layout;
    public InventoryManager inventory;
    public NPCSpawner spawner;
    public UIPanels panels;
    public CameraController cameraController;

    [Header("Live state")]
    [SerializeField] private GamePhase phase = GamePhase.ChooseDifficulty;

    public GamePhase Phase => phase;
    public IDifficultyStrategy Difficulty { get; private set; }
    public HaggleSystem Haggle { get; private set; }

    // Parts on this same GameObject
    public DayClock Clock { get; private set; }
    public Wallet Wallet { get; private set; }
    public Market Market { get; private set; }
    public DayProgress Progress { get; private set; }
    public HexagonStock Hexagons { get; private set; }
    public ShapeLookFactory ShapeLooks { get; private set; } // Flyweight Factory

    public bool ShopIsActive => phase == GamePhase.Preparation || phase == GamePhase.ShopOpen;

    // A thief's chance: you're looking at the Inventory Table, haggling, or reading a menu panel.
    public bool IsPlayerDistracted => cameraController.IsLookingAtInventory || Haggle.IsOpen || panels.IsMenuOpen;

    void Awake()
    {
        // --- The singleton rule ---
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Clock = GetComponent<DayClock>();
        Wallet = GetComponent<Wallet>();
        Market = GetComponent<Market>();
        Progress = GetComponent<DayProgress>();
        Hexagons = GetComponent<HexagonStock>();
        ShapeLooks = GetComponent<ShapeLookFactory>();

        NPC.Active.Clear();
        Haggle = new HaggleSystem();
        inventory.Init(layout);
        Clock.ClosingTime += CloseShop;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Clock.ClosingTime -= CloseShop;
        Instance = null;
    }

    // Difficulty buttons. The button passes in the difficulty STRATEGY object.
    public void StartNewGame(IDifficultyStrategy chosenDifficulty)
    {
        Difficulty = chosenDifficulty;
        ClearShop();

        Wallet.ResetTo(Difficulty.StartingMoney);
        Hexagons.ResetStock();
        BeginPreparation(1);
    }

    // "Open Store" button.
    public void OpenShop()
    {
        if (phase != GamePhase.Preparation) return;

        phase = GamePhase.ShopOpen;
        cameraController.LookAtShop();
        spawner.BeginDay();
        Clock.StartRunning();
    }

    // "Next Day" button (only shown if you passed).
    public void GoToNextDay()
    {
        BeginPreparation(Progress.Day + 1);
    }

    // "Restart from Day 1" button: same difficulty, everything reset.
    public void RestartSameDifficulty()
    {
        StartNewGame(Difficulty);
    }

    // "Change Difficulty" button: back to the title panel.
    public void ReturnToTitle()
    {
        ClearShop();
        phase = GamePhase.ChooseDifficulty;
    }

    private void BeginPreparation(int day)
    {
        phase = GamePhase.Preparation;
        Clock.ResetToOpening();
        Market.RollPrice();
        cameraController.LookAtShop();
        Progress.BeginDay(day, Market.PriceToday, Difficulty);
    }

    // Called by DayClock at 6 PM.
    private void CloseShop()
    {
        Haggle.Close();
        spawner.RemoveAllNPCs(); // a thief still holding a shape at closing time gets away with it
        phase = GamePhase.DayReport;
        cameraController.LookAtShop();
    }

    private void ClearShop()
    {
        Clock.Stop();
        Haggle.Close();
        spawner.RemoveAllNPCs();
        inventory.Clear();
    }
}