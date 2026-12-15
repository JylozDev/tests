namespace Game.Battle.PlayerContextMenu.Updaters;

public class PlayerContextMenuUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public BattleModel battleModel; //Field offset: 0x20
		public IDisposable disposableContent; //Field offset: 0x28
		public IInputHandler handler; //Field offset: 0x30

		public <>c__DisplayClass8_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IRegisterDisposable _disposable; //Field offset: 0x10
	private IUpdater _updater; //Field offset: 0x18
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x20
	private readonly PlayerContextMenuActions _playerContextMenuActions; //Field offset: 0x28
	private readonly RealmBattleStateModel _battleStateModel; //Field offset: 0x30
	private readonly BattleModel _battleModel; //Field offset: 0x38
	private readonly ClanModel _clanModel; //Field offset: 0x40
	private readonly GeneralContextActionRules _contextActionRules; //Field offset: 0x48

	public PlayerContextMenuUpdater(BattleModel battleModel, GlobalModel globalModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, InputActions inputActions, InputHandlersManager inputHandlersManager, Transform canvasParent, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, IRegisterDisposable disposable) { }

	private bool GetButtonActive(ContextMenuButtonType button) { }

	private bool GetIsClanActive() { }

	private bool GetIsPartyActive() { }

	public override void Update() { }

}

