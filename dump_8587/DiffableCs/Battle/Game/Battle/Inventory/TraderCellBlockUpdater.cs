namespace Game.Battle.Inventory;

public class TraderCellBlockUpdater : IUpdater
{
	private readonly TraderItemMoveContext _itemMoveContext; //Field offset: 0x10
	private readonly BlockedSlotsModel _buyBlockedSlotsModel; //Field offset: 0x18
	private readonly BlockedSlotsModel _lockedTraderItemByLocationTier; //Field offset: 0x20
	private readonly BlockedSlotsModel _lockedTraderItemByVendorTree; //Field offset: 0x28
	private readonly DirtyCashModel _laptopDirtyCashModel; //Field offset: 0x30
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x38
	private readonly long _playerPublicId; //Field offset: 0x40
	private readonly SettlementBonusModel _settlementBonusModel; //Field offset: 0x48
	private readonly BattleModeDescription _battleMode; //Field offset: 0x50
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x58
	private readonly RealmVersion _realmVersion; //Field offset: 0x60
	private Nullable<Int32> _lastCoins; //Field offset: 0x64
	private bool _wasBlocked; //Field offset: 0x6C
	private bool _wasLockByLocationTier; //Field offset: 0x6D
	private bool _wasLockByVendorTree; //Field offset: 0x6E
	private InventoryItemDescription _wasBuyItem; //Field offset: 0x70

	public TraderCellBlockUpdater(TraderItemMoveContext itemMoveContext, PlayerEntityModel playerEntityModel, IRegisterDisposable disposable, SettlementBonusModel settlementBonusModel, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel, DirtyCashModel laptopDirtyCashModel, RealmVersion realmVersion) { }

	[CompilerGenerated]
	private void <.ctor>b__16_0() { }

	public override void Update() { }

}

