namespace Game.Battle.Laptop.ShopBuy;

public class TraderSlotsPackUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public InventoryItemDescription item; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal bool <RepackSlotsWithoutFilters>b__0(InventoryItemTypeViewDescription t) { }

	}

	private readonly TraderInventoryModel _inventoryModel; //Field offset: 0x10
	private readonly TraderInventoryDescription _traderInventoryDescription; //Field offset: 0x18
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "index"})]
	private readonly List<ValueTuple`2<InventoryItemDescription, Int32>> _cache; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"item", "index"})]
	private readonly List<ValueTuple`2<InventoryItemDescription, Int32>> _categoryItems; //Field offset: 0x30
	private readonly IDataObserver _observer; //Field offset: 0x38
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodesModel; //Field offset: 0x40
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x48
	private readonly LocationDescription _location; //Field offset: 0x50
	private readonly RealmVersion _realmVersion; //Field offset: 0x58
	private readonly ReplicationClock _replicationClock; //Field offset: 0x60
	private readonly TraderShowcaseView _showcaseView; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"filter", "subFilter"})]
	private ValueTuple<Int32, Int32> _currentFilter; //Field offset: 0x70
	private int _imprisonmentYears; //Field offset: 0x78

	public TraderSlotsPackUpdater(TraderInventoryModel inventoryModel, LaptopDialogModel dialogModel, PlayerEntityModel player, IRegisterDisposable registerDisposable, LocationDescription location, RealmVersion realmVersion, TraderShowcaseView showcaseView) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	private void AddNewFilterCash() { }

	private bool IsLockedByImprisonmentYears(InventoryItemDescription item) { }

	private int LastLine(int lastLine, TierDescription tier) { }

	private int PackItemsToSlotsFromLine(List<ValueTuple`2<InventoryItemDescription, Int32>> items, int startLine) { }

	private void RepackSlotsWithFilters() { }

	private void RepackSlotsWithoutFilters() { }

	public override void Update() { }

}

