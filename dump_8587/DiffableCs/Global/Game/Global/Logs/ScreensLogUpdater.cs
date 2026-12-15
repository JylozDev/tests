namespace Game.Global.Logs;

public class ScreensLogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0, 0, 0})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"current", "last"})]
		public static Action<Scope, ValueTuple`2<IScreenModel, IScreenModel>> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SetSentryData>b__6_0(Scope scope, ValueTuple<IScreenModel, IScreenModel> state) { }

	}

	private const string _sentryCurrentKey = "game.screen.current"; //Field offset: 0x0
	private const string _sentryLastKey = "game.screen.last"; //Field offset: 0x0
	private readonly ScreensModel _screensModel; //Field offset: 0x10
	private IScreenModel _currentScreen; //Field offset: 0x18

	public ScreensLogUpdater(ScreensModel screensModel) { }

	private void SetSentryData(IScreenModel current, IScreenModel last) { }

	public override void Update() { }

}

