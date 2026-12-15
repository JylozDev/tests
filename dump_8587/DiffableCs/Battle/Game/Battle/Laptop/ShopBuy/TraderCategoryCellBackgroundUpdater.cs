namespace Game.Battle.Laptop.ShopBuy;

public class TraderCategoryCellBackgroundUpdater : IUpdater
{
	private readonly TraderShowcaseView _showcaseView; //Field offset: 0x10
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x18
	private readonly TraderInventoryModel _inventoryModel; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly LaptopViewDescriptions _laptopViewDescriptions; //Field offset: 0x30
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x38
	private readonly RealmVersion _realmVersion; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"filter", "subFilter"})]
	private ValueTuple<Int32, Int32> _selectedFilter; //Field offset: 0x44

	public TraderCategoryCellBackgroundUpdater(LaptopDialogView view, LaptopDialogModel dialogModel, TraderInventoryModel inventoryModel, BattleModeDescription battleMode, LaptopViewDescriptions laptopViewDescriptions, RegionUserSettlementModel settlementModel, RealmVersion realmVersion) { }

	private void ReInitialize() { }

	public override void Update() { }

}

