namespace Game.Battle.Entities.Trader.Dialog;

public class BarterDialogInputHandler : IInputHandler
{
	[CompilerGenerated]
	private struct <OnDeal>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public BarterDialogInputHandler <>4__this; //Field offset: 0x28
		private int <recipeIndex>5__2; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float _barterDealCooldown = 0,45; //Field offset: 0x0
	private static readonly HashSet<IInventorySlotModel> _slotsToUnset; //Field offset: 0x0
	private readonly BarterDialogModel _dialogModel; //Field offset: 0x10
	private readonly IRoomConnection _battleRoom; //Field offset: 0x18
	private readonly BarterDialogView _dialogView; //Field offset: 0x20
	private readonly BattleUISoundModel _battleUiSoundModel; //Field offset: 0x28
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x30
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x38
	private readonly BattleModel _battleModel; //Field offset: 0x40
	private readonly GlobalLocalizationKeys _globalLocalizationKeys; //Field offset: 0x48
	private readonly LocalizationKeys _localizationKeys; //Field offset: 0x50
	private readonly InventoryItemViewDescriptions _inventoryItemsViewDescription; //Field offset: 0x58
	private bool _isInProgress; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ValueTuple<InputMask, IUpdater>[] <Handlers>k__BackingField; //Field offset: 0x68

	public override ValueTuple<InputMask, IUpdater>[] Handlers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override InputHandlerPriority Priority
	{
		 get { } //Length: 6
	}

	private static BarterDialogInputHandler() { }

	public BarterDialogInputHandler(GlobalModel globalModel, BattleModel battleModel, InputActions inputActions, IRoomConnection battleRoom, BarterDialogView dialogView, BattleUISoundModel battleUiSoundModel, PointerButtonsItemModel itemsForTooltipModel, List<RectTransform> rectTransforms, List<PointerButtonView> views, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent) { }

	[CompilerGenerated]
	public override ValueTuple<InputMask, IUpdater>[] get_Handlers() { }

	public override InputHandlerPriority get_Priority() { }

	private void OnClose() { }

	[AsyncStateMachine(typeof(<OnDeal>d__14))]
	private void OnDeal() { }

	private void OnRecipeClicked(int index) { }

}

