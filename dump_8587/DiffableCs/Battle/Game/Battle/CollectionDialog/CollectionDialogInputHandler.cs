namespace Game.Battle.CollectionDialog;

public class CollectionDialogInputHandler : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CollectionDialogInputHandler <>4__this; //Field offset: 0x10
		public ModalDialogBuilder builder; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <OnRefreshClick>g__PrimaryButtonAction|0() { }

	}

	[CompilerGenerated]
	private struct <OnCollectClick>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CollectionDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Refresh>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CollectionDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly int _id; //Field offset: 0x10
	private readonly CollectionTable _currentInventoryModel; //Field offset: 0x18
	private readonly IRoomConnection _battleRoomConnection; //Field offset: 0x20
	private readonly ICollectionTableModel _collectionTableModel; //Field offset: 0x28
	private readonly CollectionDialogView _view; //Field offset: 0x30
	private readonly InputActions _inputActions; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private readonly IUpdater _updater; //Field offset: 0x48
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x50
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x58
	private readonly Text<Int32> _refreshPopupDescription; //Field offset: 0x60
	private readonly GlobalUISoundModel _globalUiSoundModel; //Field offset: 0x68
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x70
	private bool _isGetRewardSending; //Field offset: 0x78
	private readonly IScreenModel _dialogModel; //Field offset: 0x80
	private bool _isRefreshSending; //Field offset: 0x88
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x90
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x98

	public CollectionDialogInputHandler(int id, CollectionTable currentInventoryModel, List<IInventoryItemMoveContext> itemMoveContexts, GlobalModel globalModel, IScreenModel dialogModel, InventoryModels inventoryModels, IRoomConnection battleRoomConnection, BattleUISoundModel battleUiSoundModel, ICollectionTableModel collectionTableModel, CollectionDialogView view, InputActions inputActions, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ClickableItemsModel<CollectionTableSlotDescription> tabsClickableItemsModel, TooltipModel tooltipModel, TooltipMiniModel tooltipMiniModel, PlayerClientModel playerClientModel, Camera uiCamera, UpdaterPool updaterPool, IRegisterDisposable registerDisposable) { }

	private void OnClickTab(CollectionTableSlotDescription slotDescription) { }

	[AsyncStateMachine(typeof(<OnCollectClick>d__20))]
	private void OnCollectClick() { }

	private void OnRefreshClick() { }

	[AsyncStateMachine(typeof(<Refresh>d__22))]
	private void Refresh() { }

	public override void Update() { }

}

