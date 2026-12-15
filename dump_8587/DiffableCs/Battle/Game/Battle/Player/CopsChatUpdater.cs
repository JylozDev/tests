namespace Game.Battle.Player;

public class CopsChatUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, IMessage> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IMessage <ResolveInChat>b__16_0(string msg) { }

	}

	private readonly IBattleData _battleData; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly ChatSourceSettings _copChatSettings; //Field offset: 0x20
	private readonly ChatsModel _chatsModel; //Field offset: 0x28
	private readonly IRoomConnection _battleRoom; //Field offset: 0x30
	private readonly ChatLocalization _chatLocalization; //Field offset: 0x38
	private readonly BlackListModel _blackListModel; //Field offset: 0x40
	private readonly BadWordsFilterModel _badWordsFilter; //Field offset: 0x48
	private readonly SystemChatMessageSource _systemChat; //Field offset: 0x50
	private readonly ChatDialogModel _chatDialog; //Field offset: 0x58
	private readonly ChatAccessRules _accessRules; //Field offset: 0x60
	private IUpdater _updater; //Field offset: 0x68
	private IRegisterDisposable _disposable; //Field offset: 0x70
	private bool _wasCop; //Field offset: 0x78

	public CopsChatUpdater(IBattleData battleData, BattleModel battleModel, GlobalModel globalModel, GlobalScreenContent globalScreenContent, IRoomConnection battleRoom, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__14_0() { }

	[CompilerGenerated]
	private void <ResolveInChat>b__16_1() { }

	private void ResolveInChat() { }

	public override void Update() { }

}

