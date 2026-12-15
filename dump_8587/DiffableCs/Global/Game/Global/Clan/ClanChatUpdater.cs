namespace Game.Global.Clan;

public class ClanChatUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, IMessage> <>9__17_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IMessage <ResolveInClan>b__17_0(string msg) { }

	}

	private readonly ClanModel _clanModel; //Field offset: 0x10
	private readonly ChatsModel _chatsModel; //Field offset: 0x18
	private readonly ChatSourceSettings _clanChatSettings; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x30
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x38
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x40
	private readonly BlackListModel _blackListModel; //Field offset: 0x48
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x50
	private readonly SystemChatMessageSource _systemChat; //Field offset: 0x58
	private readonly SystemChatMessageSource _clanBattleChat; //Field offset: 0x60
	private readonly ExpiringResourceModel _chatCooldown; //Field offset: 0x68
	private IUpdater _updater; //Field offset: 0x70
	private IRegisterDisposable _disposable; //Field offset: 0x78
	private bool _wasInClan; //Field offset: 0x80

	public ClanChatUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0() { }

	[CompilerGenerated]
	private void <ResolveInClan>b__17_1() { }

	private void ResolveInClan() { }

	public override void Update() { }

}

