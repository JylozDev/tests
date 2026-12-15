namespace Game.Battle.Inventory;

public class InventorySelectedModel
{
	[CompilerGenerated]
	private IItemMoveContext <ItemContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <NeedHighlightItem>k__BackingField; //Field offset: 0x18

	public bool HasItemContext
	{
		 get { } //Length: 9
	}

	public private IItemMoveContext ItemContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool NeedHighlightItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public InventorySelectedModel() { }

	public void ClearItemContext() { }

	public bool get_HasItemContext() { }

	[CompilerGenerated]
	public IItemMoveContext get_ItemContext() { }

	[CompilerGenerated]
	public bool get_NeedHighlightItem() { }

	[CompilerGenerated]
	private void set_ItemContext(IItemMoveContext value) { }

	[CompilerGenerated]
	public void set_NeedHighlightItem(bool value) { }

	public void SetItemContext(IItemMoveContext item) { }

}

