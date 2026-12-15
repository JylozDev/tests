namespace Game.Battle.Entities.Roulette.RouletteInventoryDialog;

public class RouletteBarterInputUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public RouletteBarterInputUpdater <>4__this; //Field offset: 0x10
		public RouletteChipDescription chipDescription; //Field offset: 0x18
		public SliderCoinsInputFieldModel sliderModel; //Field offset: 0x20
		public bool isSellingChips; //Field offset: 0x28
		public int recipeIndex; //Field offset: 0x2C
		public int maxCanExchangeAmount; //Field offset: 0x30

		public <>c__DisplayClass16_0() { }

		internal void <OnExchangeClick>b__0() { }

		internal bool <OnExchangeClick>b__1() { }

	}

	[CompilerGenerated]
	private struct <OnExchangeConfirm>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RouletteBarterInputUpdater <>4__this; //Field offset: 0x28
		public RouletteChipDescription chipDescription; //Field offset: 0x30
		public int amount; //Field offset: 0x38
		public bool isSellingChips; //Field offset: 0x3C
		public int recipeIndex; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly RouletteInventory _currentInventoryModel; //Field offset: 0x18
	private readonly IInventoryModel _playerInventory; //Field offset: 0x20
	private readonly TabData<RouletteTab> _currentTab; //Field offset: 0x28
	private readonly RouletteBarterModel _barterModel; //Field offset: 0x30
	private readonly IRoomConnection _roomConnection; //Field offset: 0x38
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x40
	private readonly InputActions _inputActions; //Field offset: 0x48
	private readonly InventoryKeys _inventoryKeys; //Field offset: 0x50
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x58
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x60
	private readonly NotificationError _notificationError; //Field offset: 0x68
	private readonly List<IUpdater> _updaters; //Field offset: 0x70
	private readonly CompositeButtonView _exchangeButton; //Field offset: 0x78
	private bool _isRequested; //Field offset: 0x80

	public RouletteBarterInputUpdater(RouletteInventory currentInventoryModel, IInventoryModel playerInventory, TabData<RouletteTab> currentTab, RouletteBarterModel barterModel, GlobalModel globalModel, BattleModel battleModel, IRoomConnection roomConnection, InputActions inputActions, RouletteInventoryDialogView view, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalizationKeys) { }

	private void OnExchangeClick() { }

	[AsyncStateMachine(typeof(<OnExchangeConfirm>d__17))]
	private void OnExchangeConfirm(RouletteChipDescription chipDescription, int amount, bool isSellingChips, int recipeIndex) { }

	private void OnRecipeClicked(int index) { }

	public override void Update() { }

}

