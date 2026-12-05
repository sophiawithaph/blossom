using System.Collections;

namespace Blossom.Engine;

public class StagedThingCollection : IReadOnlyCollection<Thing>
{
    private readonly List<Thing> mountedItems = [];
    private readonly List<Thing> mountItems = [];
    private readonly List<Thing> dismountItems = [];

    public int Count => mountedItems.Count;

    public void Mount(Thing item)
    {
        mountItems.Add(item);
    }

    public void Dismount(Thing item)
    {
        dismountItems.Add(item);
    }

    internal void ApplyStagedChanges()
    {
        // Remove all exclude items.
        foreach (var dismountItem in dismountItems)
            mountedItems.Remove(dismountItem);

        // Add all include items.
        mountedItems.AddRange(mountItems);

        dismountItems.Clear();
        mountItems.Clear();
    }

    public List<Thing>.Enumerator GetEnumerator() => mountedItems.GetEnumerator();

    IEnumerator<Thing> IEnumerable<Thing>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}