namespace Game.Global.Logs;

public class PlayerLogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__6_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__6_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Update>b__6_0(Scope scope, string value) { }

		internal void <Update>b__6_1(Scope scope, string value) { }

	}

	private const string _sentryIdKey = "game.uid"; //Field offset: 0x0
	private readonly AuthorizationInfo _authorizationInfo; //Field offset: 0x10
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x18
	private string _privateId; //Field offset: 0x20
	private string _nickname; //Field offset: 0x28

	public PlayerLogUpdater(AuthorizationInfo authorizationInfo, PublicIdModel publicIdModel) { }

	public override void Update() { }

}

