namespace Game.Battle.EntityModel.Roulette.RouletteDialog;

public class RouletteDialogInputHandler : IUpdater
{
	[CompilerGenerated]
	private struct <OnApplyBet>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RouletteDialogInputHandler <>4__this; //Field offset: 0x28
		public RouletteBetDescription betDescription; //Field offset: 0x30
		private object <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRevokeAllBets>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RouletteDialogInputHandler <>4__this; //Field offset: 0x28
		private object <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <OnRevokeBet>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public RouletteDialogInputHandler <>4__this; //Field offset: 0x28
		public RouletteBetDescription betDescription; //Field offset: 0x30
		private RouletteChipDescription <maxChip>5__2; //Field offset: 0x38
		private RouletteChipDescription <selectedChip>5__3; //Field offset: 0x40
		private object <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int BetChipsAmount = 1; //Field offset: 0x0
	private readonly RouletteDialogModel _dialogModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly IRoomConnections _roomConnections; //Field offset: 0x28
	private readonly RouletteDialogView _view; //Field offset: 0x30
	private readonly RouletteViewDescriptions _rouletteViewDescriptions; //Field offset: 0x38
	private readonly CharacterRouletteRewardModel _rouletteRewardModel; //Field offset: 0x40
	private readonly IInventoryModel _playerInventory; //Field offset: 0x48
	private readonly NotificationError _notificationError; //Field offset: 0x50
	private readonly Text<Money> _betLimitReachedNotification; //Field offset: 0x58
	private readonly List<IUpdater> _updaters; //Field offset: 0x60
	private bool _isInProgress; //Field offset: 0x68

	public RouletteDialogInputHandler(RouletteDialogModel dialogModel, BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, RouletteDialogView view, ClickableItemsModel<RouletteChipDescription> selectionClickableItemsModel, BattleScreenContent battleScreenContent, NumberSuffixViewDescriptions numberSuffixViewDescriptions) { }

	private void CloseDialog() { }

	private bool HasSpaceToRevokeAllBets(int playerId) { }

	private bool HasSpaceToRevokeBet(RouletteBetDescription betDescription, int playerId) { }

	[AsyncStateMachine(typeof(<OnApplyBet>d__17))]
	private void OnApplyBet(RouletteBetDescription betDescription) { }

	private void OnBetClicked(RouletteBetDescription betDescription, bool isAddBet) { }

	private void OnChipSelectionClicked(RouletteChipDescription chipDescription) { }

	private void OnEmptySelectionClicked() { }

	[AsyncStateMachine(typeof(<OnRevokeAllBets>d__18))]
	private void OnRevokeAllBets() { }

	[AsyncStateMachine(typeof(<OnRevokeBet>d__19))]
	private void OnRevokeBet(RouletteBetDescription betDescription) { }

	private void OpenInventory() { }

	private void ShowNeedToTakeRewardNotification() { }

	private bool TryGetPlayerMaxBet(PlayerEntityModel player, RouletteBetDescription betDescription, out RouletteChipDescription maxChip) { }

	public override void Update() { }

}

