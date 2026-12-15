namespace Game.Battle.ShopSplit;

public class ShopSplitModel
{
	internal enum Intentions : int
	{
		Close = 0,
		Open = 1,
	}

	[CompilerGenerated]
	private Intentions <Intention>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <Cost>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IItemMoveContext <ToContext>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private InventoryItemDescription <BuyItem>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private TraderInventoryDescription <TraderInventory>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <CostPerItem>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <MaxCount>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private Action <OnBuy>k__BackingField; //Field offset: 0x40

	public private InventoryItemDescription BuyItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int Cost
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int CostPerItem
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Intentions Intention
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int MaxCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Action OnBuy
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IItemMoveContext ToContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TraderInventoryDescription TraderInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ShopSplitModel() { }

	[CompilerGenerated]
	public InventoryItemDescription get_BuyItem() { }

	[CompilerGenerated]
	public int get_Cost() { }

	[CompilerGenerated]
	public int get_CostPerItem() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public Intentions get_Intention() { }

	[CompilerGenerated]
	public int get_MaxCount() { }

	[CompilerGenerated]
	public Action get_OnBuy() { }

	[CompilerGenerated]
	public IItemMoveContext get_ToContext() { }

	[CompilerGenerated]
	public TraderInventoryDescription get_TraderInventory() { }

	[CompilerGenerated]
	private void set_BuyItem(InventoryItemDescription value) { }

	[CompilerGenerated]
	private void set_Cost(int value) { }

	[CompilerGenerated]
	private void set_CostPerItem(int value) { }

	[CompilerGenerated]
	private void set_Count(int value) { }

	[CompilerGenerated]
	private void set_Intention(Intentions value) { }

	[CompilerGenerated]
	private void set_MaxCount(int value) { }

	[CompilerGenerated]
	private void set_OnBuy(Action value) { }

	[CompilerGenerated]
	private void set_ToContext(IItemMoveContext value) { }

	[CompilerGenerated]
	private void set_TraderInventory(TraderInventoryDescription value) { }

	public void SetClose() { }

	public void SetCount(int count) { }

	public void SetOpen(IItemMoveContext to, InventoryItemDescription buyItem, TraderInventoryDescription traderInventory, int costPerItem, int maxCount, Action onBuy) { }

	private void UpdateCost() { }

}

