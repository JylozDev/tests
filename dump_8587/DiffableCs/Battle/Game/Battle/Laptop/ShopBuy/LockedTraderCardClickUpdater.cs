namespace Game.Battle.Laptop.ShopBuy;

public class LockedTraderCardClickUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Sprite icon; //Field offset: 0x10
		public LockedTraderCardClickUpdater <>4__this; //Field offset: 0x18
		public VendorTreeNodeDescription node; //Field offset: 0x20

		public <>c__DisplayClass26_0() { }

		internal Sprite <OpenUnlockDialog>b__0() { }

		internal void <OpenUnlockDialog>b__1() { }

		internal bool <OpenUnlockDialog>b__2() { }

	}

	[CompilerGenerated]
	private struct <Unlock>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public LockedTraderCardClickUpdater <>4__this; //Field offset: 0x28
		public VendorTreeNodeDescription node; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly InventoryModels _inventoryModels; //Field offset: 0x20
	private readonly VendorTreeDialogModel _vendorTreeDialogModel; //Field offset: 0x28
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x30
	private readonly TooltipModel _tooltipModel; //Field offset: 0x38
	private readonly IRoomConnection _roomConnection; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly DirtyCashModel _dirtyCashModel; //Field offset: 0x50
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x58
	private readonly BattleModeDescription _battleMode; //Field offset: 0x60
	private readonly INow _now; //Field offset: 0x68
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x70
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x78
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x80
	private readonly Text<Int32> _lockOnLocationHint; //Field offset: 0x88
	private readonly Text<Money> _unlockDescription; //Field offset: 0x90
	private readonly Text<Money> _unlockButton; //Field offset: 0x98
	private readonly UnlockCardIconDescription _unlockIcon; //Field offset: 0xA0
	private readonly RealmVersion _realmVersion; //Field offset: 0xA8
	private bool _isDisposed; //Field offset: 0xAC
	private bool _isUnlockInProgress; //Field offset: 0xAD

	public LockedTraderCardClickUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, IRoomConnection roomConnection, InputActions inputActions, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__22_0() { }

	private bool CanConfirmUnlock(VendorTreeNodeDescription node) { }

	private void CloseTooltip() { }

	private void OnLockedCardClick(TraderItemMoveContext context, TraderCardState state) { }

	private void OnUnlockConfirmed(VendorTreeNodeDescription node) { }

	private void OpenUnlockDialog(VendorTreeNodeDescription node, InventoryItemDescription item) { }

	[AsyncStateMachine(typeof(<Unlock>d__29))]
	private void Unlock(VendorTreeNodeDescription node) { }

	public override void Update() { }

}

