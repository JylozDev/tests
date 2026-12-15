namespace Game.Global.Clan.RankDialog;

public class ClanRankDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <.ctor>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public IDisposable disposableContent; //Field offset: 0x10
		public ClanRankDialogInputUpdater handler; //Field offset: 0x18
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass6_1() { }

		internal void <.ctor>b__1() { }

	}

	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly ClanRankDialogModel _dialogModel; //Field offset: 0x18
	private readonly ClanRankDialogView _dialogView; //Field offset: 0x20
	private readonly ClanMemberModel _clanMember; //Field offset: 0x28
	private readonly ClanModel _clanModel; //Field offset: 0x30
	private readonly long _publicId; //Field offset: 0x38

	public ClanRankDialogUpdater(GlobalModel globalModel, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable, Transform dialogContainer, GlobalScreenContent globalScreenContent, IRoomConnections roomConnections) { }

	private bool CanSelect() { }

	public override void Update() { }

}

