namespace Game.Battle.TraderInventory;

public class TraderInventoryModel : IInventoryModel
{
	[CompilerGenerated]
	private readonly LocationNpcDescription <Trader>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventoryCellsSizeDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TraderSlotsModel <TraderSlots>k__BackingField; //Field offset: 0x20
	private readonly LocationDescription _locationDescription; //Field offset: 0x28
	private readonly BattleModeDescription _battleMode; //Field offset: 0x30
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x38

	public override InventoryCellsSizeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int LinesCount
	{
		 get { } //Length: 26
	}

	public override IInventorySlotsModel Slots
	{
		 get { } //Length: 5
	}

	public override int TakeOnlyLinesCount
	{
		 get { } //Length: 3
	}

	public LocationNpcDescription Trader
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderSlotsModel TraderSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TraderInventoryModel(InventoryData data, LocationNpcDescription trader, LocationDescription locationDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel) { }

	public bool CanBuyItemOnLocation(BuyItemSlotModel buyItemSlotModel, RealmVersion realmVersion) { }

	[CompilerGenerated]
	public override InventoryCellsSizeDescription get_Description() { }

	public override int get_LinesCount() { }

	public override IInventorySlotsModel get_Slots() { }

	public override int get_TakeOnlyLinesCount() { }

	[CompilerGenerated]
	public LocationNpcDescription get_Trader() { }

	[CompilerGenerated]
	public TraderSlotsModel get_TraderSlots() { }

	public BuyItemSlotModel GetBuyItem(InventorySlotDescription slot) { }

	public override bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

