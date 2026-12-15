namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class MainSentryEventProcessor : ISentryEventProcessor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SentryThread, Boolean> <>9__17_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Process>b__17_1(SentryThread t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IDictionary<String, String> cultureInfoMapped; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <Process>b__0(KeyValuePair<String, String> p) { }

	}

	internal const string CultureInfoKey = "Current Culture"; //Field offset: 0x0
	internal const string CurrentUiCultureKey = "Current UI Culture"; //Field offset: 0x0
	internal const string MemoryInfoKey = "Memory Info"; //Field offset: 0x0
	internal const string ThreadPoolInfoKey = "ThreadPool Info"; //Field offset: 0x0
	internal const string IsDynamicCodeKey = "Dynamic Code"; //Field offset: 0x0
	internal const string IsDynamicCodeCompiledKey = "Compiled"; //Field offset: 0x0
	internal const string IsDynamicCodeSupportedKey = "Supported"; //Field offset: 0x0
	private readonly Enricher _enricher; //Field offset: 0x10
	private readonly SentryOptions _options; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<ISentryStackTraceFactory> <SentryStackTraceFactoryAccessor>k__BackingField; //Field offset: 0x20

	[Nullable(2)]
	internal string Distribution
	{
		[NullableContext(2)]
		internal get { } //Length: 30
	}

	[Nullable(2)]
	internal string Release
	{
		[NullableContext(2)]
		internal get { } //Length: 41
	}

	internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public MainSentryEventProcessor(SentryOptions options, Func<ISentryStackTraceFactory> sentryStackTraceFactoryAccessor) { }

	private static void AddMemoryInfo(SentryContexts contexts) { }

	private static void AddThreadPoolInfo(SentryContexts contexts) { }

	private static IDictionary<String, String> CultureInfoToDictionary(CultureInfo cultureInfo) { }

	[NullableContext(2)]
	internal string get_Distribution() { }

	[NullableContext(2)]
	internal string get_Release() { }

	[CompilerGenerated]
	internal Func<ISentryStackTraceFactory> get_SentryStackTraceFactoryAccessor() { }

	public override SentryEvent Process(SentryEvent event) { }

}

