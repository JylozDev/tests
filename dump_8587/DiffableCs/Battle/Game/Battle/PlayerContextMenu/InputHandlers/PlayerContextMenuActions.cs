namespace Game.Battle.PlayerContextMenu.InputHandlers;

public class PlayerContextMenuActions
{
	[CompilerGenerated]
	private struct <AddToClan>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public PlayerContextMenuActions <>4__this; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly PlayerContextMenuModel _playerContextMenuModel; //Field offset: 0x10
	private readonly IRoomConnections _roomConnections; //Field offset: 0x18
	private readonly Func<ContextMenuButtonType, Boolean> _getButtonActive; //Field offset: 0x20
	private readonly PlayerContextMenuView _view; //Field offset: 0x28
	private readonly GlobalLocalizationKeys _globalLocalization; //Field offset: 0x30
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x38
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x40
	private readonly ClanModel _clanModel; //Field offset: 0x48
	private readonly BattleModel _battleModel; //Field offset: 0x50
	private readonly GlobalModel _globalModel; //Field offset: 0x58
	private readonly BlackListModel _blackListModel; //Field offset: 0x60
	private readonly RealmBattleStateModel _battleStateModel; //Field offset: 0x68
	private readonly PrivateChatContext _privateChatContext; //Field offset: 0x70
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x78

	public PlayerContextMenuActions(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections, Func<ContextMenuButtonType, Boolean> getButtonActive, PlayerContextMenuView view, GeneralContextActionRules contextActionRules) { }

	private void AddFriend() { }

	[AsyncStateMachine(typeof(<AddToClan>d__20))]
	private void AddToClan() { }

	private void AddToGroup() { }

	private void AddToOrRemoveFromBlackList() { }

	private void Chat() { }

	public void CloseDialog() { }

	public Action GetActionBasedOnType(ContextMenuButtonType contextMenuButtonType) { }

	private void Report() { }

}

