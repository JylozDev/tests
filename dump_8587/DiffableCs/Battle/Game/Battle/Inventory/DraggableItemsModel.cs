namespace Game.Battle.Inventory;

public class DraggableItemsModel
{
	private readonly Dictionary<IItemMoveContext, DraggableItemView> _items; //Field offset: 0x10

	public Dictionary<IItemMoveContext, DraggableItemView> Items
	{
		 get { } //Length: 5
	}

	public DraggableItemsModel() { }

	public void Add(IItemMoveContext model, DraggableItemView view) { }

	public Dictionary<IItemMoveContext, DraggableItemView> get_Items() { }

	public void Remove(IItemMoveContext model) { }

	public bool TryGetValue(IItemMoveContext model, out DraggableItemView item) { }

}

