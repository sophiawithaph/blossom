using System.Collections;

namespace Blossom.Engine;

public class StagedThingCollection : IReadOnlyCollection<Thing>
{
    private readonly List<Thing> items = [];
    private readonly List<Thing> attachItems = [];
    private readonly List<Thing> detatchItems = [];

    public int Count => items.Count;

    public void Attach(Thing item)
    {
        attachItems.Add(item);
    }

    public void Detach(Thing item)
    {
        detatchItems.Add(item);
    }

    internal void ApplyStagedChanges()
    {
        // Remove all exclude items.
        foreach (var detachItem in detatchItems)
            items.Remove(detachItem);

        // Add all include items.
        items.AddRange(attachItems);

        detatchItems.Clear();
        attachItems.Clear();
    }

    public List<Thing>.Enumerator GetEnumerator() => items.GetEnumerator();

    IEnumerator<Thing> IEnumerable<Thing>.GetEnumerator() => GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}