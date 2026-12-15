namespace Game.Battle.Inventory;

public class ScrollableItemsModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"scroll", "scrollSector"})]
	private readonly Dictionary<IItemMoveContext, ValueTuple`2<ScrollRect, Single>> _items; //Field offset: 0x10

	public ScrollableItemsModel() { }

	public void Add(IItemMoveContext model, ScrollRect scroll, float scrollSector) { }

	public void Remove(IItemMoveContext model) { }

	public bool TryGetValue(IItemMoveContext model, out ValueTuple<ScrollRect, Single>& item) { }

}

