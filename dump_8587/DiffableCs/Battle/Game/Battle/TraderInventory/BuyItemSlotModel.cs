namespace Game.Battle.TraderInventory;

public class BuyItemSlotModel
{
	[CompilerGenerated]
	private InventoryItemDescription <BuyItem>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <BuyItemIndex>k__BackingField; //Field offset: 0x18
	private TierDescription _tier; //Field offset: 0x20

	public private InventoryItemDescription BuyItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int BuyItemIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BuyItemSlotModel() { }

	public void ClearBuyItem() { }

	[CompilerGenerated]
	public InventoryItemDescription get_BuyItem() { }

	[CompilerGenerated]
	public int get_BuyItemIndex() { }

	[CompilerGenerated]
	private void set_BuyItem(InventoryItemDescription value) { }

	[CompilerGenerated]
	private void set_BuyItemIndex(int value) { }

	public void SetBuyItem(InventoryItemDescription buyItem, int buyItemIndex, TierDescription tier) { }

	public bool TryGetTier(out TierDescription tier) { }

}

