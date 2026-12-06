// Bir güçlendirici için çalışma anı kaydı: durum ve butonu. Hak sayısı kalıcı envanterdedir (BoosterInventory).
public class PowerUpSlot
{
    public PowerUpManager Manager { get; }
    public PowerUpDefinition Definition { get; }
    public BoosterButtonView View { get; }
    public PowerUpRuntime Runtime { get; internal set; }

    public int Count => BoosterInventory.Get(Definition);
    public bool IsUnlocked { get; internal set; }
    public bool IsActive { get; private set; }

    internal PowerUpSlot(PowerUpManager manager, PowerUpDefinition definition, BoosterButtonView view)
    {
        Manager = manager;
        Definition = definition;
        View = view;
    }

    public void Add(int amount)
    {
        BoosterInventory.Add(Definition, amount);
        Refresh();
    }

    public void Consume()
    {
        if (Count <= 0) return;
        BoosterInventory.Add(Definition, -1);
        Refresh();
    }

    public void SetActive(bool active)
    {
        IsActive = active;
        Refresh();
    }

    // 0..1; süreli güçlendiricilerde kalan süre halkası.
    public void SetProgress(float normalized)
    {
        View.SetTimer(normalized);
    }

    internal void Refresh()
    {
        View.SetCount(Count);
        View.SetState(!IsUnlocked ? BoosterVisualState.Locked
                    : IsActive ? BoosterVisualState.Active
                    : Count > 0 ? BoosterVisualState.Ready
                    : BoosterVisualState.Empty);
    }
}
