namespace Game.Global.Clan.ClanBattleEnterDialog;

public class ClanBattleEnterDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanRankDescription, Boolean> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__3_0(ClanRankDescription rank) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IDisposableContent<ClanBattleEnterDialogView> content; //Field offset: 0x20
		public IInputHandler handler; //Field offset: 0x28

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__1() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly ClanModel _clanModel; //Field offset: 0x18
	private readonly ClanBattleEnterDialogModel _dialogModel; //Field offset: 0x20

	public ClanBattleEnterDialogUpdater(GlobalModel globalModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRoomConnections roomConnections, IRegisterDisposable registerDisposable, InputActions inputActions, InputHandlersManager inputHandlersManager) { }

	public override void Update() { }

}

