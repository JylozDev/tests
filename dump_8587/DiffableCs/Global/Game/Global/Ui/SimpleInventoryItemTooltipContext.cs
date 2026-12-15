namespace Game.Global.UI;

public class SimpleInventoryItemTooltipContext : ITooltipContext
{
	[CompilerGenerated]
	private readonly InventoryItemDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <HideInventoryItemCost>k__BackingField; //Field offset: 0x18

	public InventoryItemDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HideInventoryItemCost
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SimpleInventoryItemTooltipContext(InventoryItemDescription description, bool hideInventoryItemCost = false) { }

	[CompilerGenerated]
	public InventoryItemDescription get_Description() { }

	[CompilerGenerated]
	public bool get_HideInventoryItemCost() { }

	public virtual string ToString() { }

}

