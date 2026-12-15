namespace Sentry.Infrastructure;

[Nullable(0)]
[NullableContext(1)]
public class FileDiagnosticLogger : DiagnosticLogger
{
	private readonly bool _alsoWriteToConsole; //Field offset: 0x18
	private readonly StreamWriter _writer; //Field offset: 0x20

	public FileDiagnosticLogger(string path, bool alsoWriteToConsole = false) { }

	public FileDiagnosticLogger(string path, SentryLevel minimalLevel, bool alsoWriteToConsole = false) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private void <.ctor>b__3_0(object _, EventArgs _) { }

	protected virtual void LogMessage(string message) { }

}

