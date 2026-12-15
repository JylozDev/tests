namespace Game.Global;

public static class LocalizationApplier
{
	[CompilerGenerated]
	private struct <LoadLocalization>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Locale> <>t__builder; //Field offset: 0x8
		public string localeId; //Field offset: 0x20
		private TaskAwaiter<LocalizationSettings> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static Locale GetStartupLocale() { }

	[AsyncStateMachine(typeof(<LoadLocalization>d__2))]
	public static Task<Locale> LoadLocalization(string localeId) { }

	public static bool TryGetByLocale(IEnum<T> descriptions, Locale locale, out T description) { }

}

