namespace Models.References.Cash.Models.References;

[BinarySerializable]
public class CashConfig
{
	[CompilerGenerated]
	private readonly Func<InventoryItemDescription> <ItemFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxCashAmountToTakeMoneyWorkbench>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MaxCashAmountToTakeCargoExchanger>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <MaxCashAmountToTakeSettlementCash>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxCashAmountToTakeCashLootNode>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <MaxCashAmountToTakeCharacterLaundering>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <TakeCashMoneyWorkbenchTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <TakeCashCargoExchangerTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly long <TakeCashSettlementCashTime>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <TakeCashLootNodeTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly long <TakeCashCharacterLaunderingTime>k__BackingField; //Field offset: 0x50

	public InventoryItemDescription Item
	{
		 get { } //Length: 37
	}

	public Func<InventoryItemDescription> ItemFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCashAmountToTakeCargoExchanger
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxCashAmountToTakeCashLootNode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxCashAmountToTakeCharacterLaundering
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxCashAmountToTakeMoneyWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxCashAmountToTakeSettlementCash
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long TakeCashCargoExchangerTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeCashCharacterLaunderingTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeCashLootNodeTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeCashMoneyWorkbenchTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long TakeCashSettlementCashTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CashConfig(Func<InventoryItemDescription> itemFunc, int maxCashAmountToTakeMoneyWorkbench, int maxCashAmountToTakeCargoExchanger, int maxCashAmountToTakeSettlementCash, int maxCashAmountToTakeCashLootNode, int maxCashAmountToTakeCharacterLaundering, long takeCashMoneyWorkbenchTime, long takeCashCargoExchangerTime, long takeCashSettlementCashTime, long takeCashLootNodeTime, long takeCashCharacterLaunderingTime) { }

	public InventoryItemDescription get_Item() { }

	[CompilerGenerated]
	public Func<InventoryItemDescription> get_ItemFunc() { }

	[CompilerGenerated]
	public int get_MaxCashAmountToTakeCargoExchanger() { }

	[CompilerGenerated]
	public int get_MaxCashAmountToTakeCashLootNode() { }

	[CompilerGenerated]
	public int get_MaxCashAmountToTakeCharacterLaundering() { }

	[CompilerGenerated]
	public int get_MaxCashAmountToTakeMoneyWorkbench() { }

	[CompilerGenerated]
	public int get_MaxCashAmountToTakeSettlementCash() { }

	[CompilerGenerated]
	public long get_TakeCashCargoExchangerTime() { }

	[CompilerGenerated]
	public long get_TakeCashCharacterLaunderingTime() { }

	[CompilerGenerated]
	public long get_TakeCashLootNodeTime() { }

	[CompilerGenerated]
	public long get_TakeCashMoneyWorkbenchTime() { }

	[CompilerGenerated]
	public long get_TakeCashSettlementCashTime() { }

}

