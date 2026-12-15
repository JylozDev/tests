namespace Game.Global.Chat;

public class RealmChatUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, IMessage> <>9__24_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IMessage <ResolveInRealm>b__24_1(string msg) { }

	}

	private readonly RegionUserRealmModel _realm; //Field offset: 0x10
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x18
	private readonly BlackListModel _blackListModel; //Field offset: 0x20
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x28
	private readonly ExpiringResourceModel _chatCooldown; //Field offset: 0x30
	private readonly SystemChatMessageSource _rulesSource; //Field offset: 0x38
	private readonly ChatSourceSettings _realmChatSettings; //Field offset: 0x40
	private readonly ChatsModel _chatsModel; //Field offset: 0x48
	private readonly IRoomConnection _regionUserRoom; //Field offset: 0x50
	private readonly ReceivedRequestsModel _receivedRequestsModel; //Field offset: 0x58
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x60
	private readonly RealmNamesViewDescription _realmNames; //Field offset: 0x68
	private readonly INow _now; //Field offset: 0x70
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x78
	private readonly ChatAccessRules _accessRules; //Field offset: 0x80
	private IUpdater _updater; //Field offset: 0x88
	private IRegisterDisposable _disposable; //Field offset: 0x90
	private bool _hasRealm; //Field offset: 0x98
	private int _realm1stName; //Field offset: 0x9C
	private int _realm2ndName; //Field offset: 0xA0
	private bool _isChatInited; //Field offset: 0xA4

	public RealmChatUpdater(GlobalModel globalModel, IRoomConnection regionUserRoom, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, ReceivedRequestsModel receivedRequestsModel) { }

	[CompilerGenerated]
	private void <.ctor>b__21_0() { }

	[CompilerGenerated]
	private bool <ResolveInRealm>b__24_0() { }

	[CompilerGenerated]
	private void <ResolveInRealm>b__24_2() { }

	private void ResolveInited() { }

	private void ResolveInRealm() { }

	public override void Update() { }

}

