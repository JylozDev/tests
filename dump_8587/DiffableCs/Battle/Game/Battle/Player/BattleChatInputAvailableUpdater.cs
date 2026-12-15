namespace Game.Battle.Player;

public class BattleChatInputAvailableUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, IMessage> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IMessage <Update>b__6_0(string msg) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ChatChannelModel chatChannel; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly ChatChannelModel _chatChannel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly IRoomConnection _battleRoom; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly ChatAccessRules _accessRules; //Field offset: 0x30

	public BattleChatInputAvailableUpdater(ChatChannelModel chatChannel, IBattleEntitiesModel battleEntitiesModel, IRoomConnection battleRoom, INow now, ChatAccessRules accessRules, IRegisterDisposable disposable) { }

	public override void Update() { }

}

