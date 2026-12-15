namespace Game.Battle.Logs;

public class TargetLogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ITargetProvider, String> <>9__8_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0, 0, 0})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"target", "provider", "time"})]
		public static Action<Scope, ValueTuple`3<String, String, String>> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <SetSentryData>b__11_0(Scope scope, ValueTuple<String, String, String> scopeData) { }

		internal string <Update>b__8_0(ITargetProvider t) { }

	}

	private const string _sentryTargetKey = "game.battle.interaction.target"; //Field offset: 0x0
	private const string _sentryProviderKey = "game.battle.interaction.provider"; //Field offset: 0x0
	private const string _sentryTimeKey = "game.battle.interaction.time"; //Field offset: 0x0
	private readonly InputModel _useInputModel; //Field offset: 0x10
	private readonly InputModel _inVehicleUseInputModel; //Field offset: 0x18
	private readonly TargetSubsystemFilters _targetSubsystems; //Field offset: 0x20
	private bool _hasInput; //Field offset: 0x28

	public TargetLogUpdater(InputModel useInputModel, InputModel inVehicleUseInputModel, TargetSubsystemFilters targetSubsystems) { }

	private string GetLocalizationKey(LocalizedString localizedString) { }

	private string GetTargetName(TargetName targetName) { }

	private void SetSentryData(string target, string provider, string time) { }

	public override void Update() { }

}

