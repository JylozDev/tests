namespace Utils.CustomLoggers;

public class Logger : ILogger
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public Logger <>4__this; //Field offset: 0x10
		public LogEnrichment logEnrichment; //Field offset: 0x18

		public <>c__DisplayClass13_0() { }

		[NullableContext(1)]
		internal void <WriteSentryIssue>b__0(Scope scope) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Logger <>4__this; //Field offset: 0x10
		public LogEnrichment logEnrichment; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		[NullableContext(1)]
		internal void <WriteSentryException>b__0(Scope scope) { }

	}

	private const string _breadcrumbsType = "default"; //Field offset: 0x0
	private readonly string _context; //Field offset: 0x10
	private readonly string _breadcrumbsCategory; //Field offset: 0x18

	public Logger(string context) { }

	private static StringBuilder AppendParameters(StringBuilder builder, LogEnrichment logEnrichment) { }

	private void ConfigureScope(Scope scope, LogEnrichment logEnrichment) { }

	public override void Log(string message, ValueTuple<String, Object>[] data) { }

	public override void Log(string message, LogEnrichment logEnrichment) { }

	public override void LogError(string message, ValueTuple<String, Object>[] data) { }

	public override void LogError(string message, LogEnrichment logEnrichment) { }

	public override Exception LogError(TException exception, LogEnrichment logEnrichment = null) { }

	public override void LogWarning(string message, ValueTuple<String, Object>[] data) { }

	public override void LogWarning(string message, LogEnrichment logEnrichment) { }

	private void WriteSentryBreadcrumb(string message, BreadcrumbLevel level, LogEnrichment logEnrichment) { }

	private void WriteSentryException(Exception exception, LogEnrichment logEnrichment) { }

	private void WriteSentryIssue(string message, LogEnrichment logEnrichment) { }

	private void WriteUnityLog(LogType logType, string message, LogEnrichment logEnrichment) { }

}

