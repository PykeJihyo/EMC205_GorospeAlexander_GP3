using UnityEngine;

public class ShapeItem : MonoBehaviour, IInteractable
{
    public ShapeDefinition Definition { get; private set; } // what kind of shape (Square, ...)
    public float Perfectness { get; private set; } // 1 - 100
    public Vector3 OriginalScale { get; private set; }
    public ShapeLook Look { get; private set; } // shared Flyweight: grade, color, material

    // Where it sits on your tables. Only InventoryManager should change these.
    public bool IsOnDisplay { get; set; }
    public int SlotIndex { get; set; } = -1;   // -1 = not on your tables (e.g. a customer's shape)
    public bool IsStolen { get; set; }

    private WorldLabel label;

    public void Initialize(ShapeDefinition definition, float perfectness, ShapeLook look)
    {
        Definition = definition;
        Perfectness = perfectness;
        Look = look;
        OriginalScale = transform.localScale;

        label = WorldLabel.Create(transform, Vector3.up * 0.8f, look.Color);
        label.SetText($"{look.Grade} {perfectness}%");
    }

    void LateUpdate()
    {
        if (label != null) label.Visible = !IsStolen;
    }

    // The hidden "fair" price: today's 100% price for this shape x perfectness.
    public float GetTrueValue()
    {
        float marketPrice = GameManager.Instance.Market.GetPrice(Definition);
        return Mathf.Round(marketPrice * Perfectness / 100f);
    }

    public ICommand GetLeftClickCommand()
    {
        if (IsOnYourTable) return new MoveShapeCommand(this, GameManager.Instance.inventory);

        IInteractable holder = GetHolder();
        return holder != null ? holder.GetLeftClickCommand() : null;
    }

    public ICommand GetRightClickCommand()
    {
        IInteractable holder = GetHolder();
        return holder != null ? holder.GetRightClickCommand() : null;
    }

    private bool IsOnYourTable => !IsStolen && SlotIndex >= 0;

    // A shape held by a thief or a customer: treat the click as clicking that person.
    private IInteractable GetHolder()
    {
        return transform.parent != null ? transform.parent.GetComponentInParent<IInteractable>() : null;
    }
}