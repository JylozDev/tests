namespace Game.Global.Logs;

public class PartyLogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__6_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Scope> <>9__7_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(1)]
		internal void <ClearSentryData>b__7_0(Scope scope) { }

		internal void <SetSentryData>b__6_0(Scope scope, string size) { }

	}

	private const string _sentryPartySizeKey = "game.party.size"; //Field offset: 0x0
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private int _partySize; //Field offset: 0x18
	private bool _hasParty; //Field offset: 0x1C

	public PartyLogUpdater(PartyModel partyModel) { }

	private void ClearSentryData() { }

	private void SetSentryData(int partySize) { }

	public override void Update() { }

}

