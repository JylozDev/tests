namespace Game.Battle.Inventory;

public class ClickableItemsModel
{
	private readonly Dictionary<IItemMoveContext, PointerButtonView> _items; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> <Items>k__BackingField; //Field offset: 0x18

	public ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClickableItemsModel() { }

	public void Add(IItemMoveContext model, PointerButtonView view) { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<IItemMoveContext, PointerButtonView> get_Items() { }

	public void Remove(IItemMoveContext model) { }

}

