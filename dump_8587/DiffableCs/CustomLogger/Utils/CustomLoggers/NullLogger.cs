namespace Utils.CustomLoggers;

public class NullLogger : ILogger
{

	public NullLogger() { }

	public override void Log(string message, ValueTuple<String, Object>[] data) { }

	public override void Log(string message, LogEnrichment logEnrichment) { }

	public override void LogError(string message, ValueTuple<String, Object>[] data) { }

	public override void LogError(string message, LogEnrichment logEnrichment) { }

	public override Exception LogError(TException exception, LogEnrichment logEnrichment = null) { }

	public override void LogWarning(string message, ValueTuple<String, Object>[] data) { }

	public override void LogWarning(string message, LogEnrichment logEnrichment) { }

}

