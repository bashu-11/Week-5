public class GadgetStore
{
    private List<Gadget> items = new List<Gadget>();

    public void AddItem(Gadget g)
    {
        items.Add(g);
    }

    public void ShowAll()
    {
        foreach (var g in items)
        {
            g.Details();

            if (g is Notebook n) n.BatteryMode();
            if (g is Mobile m) m.CameraOn();
        }
    }
}