namespace Utils.CustomLoggers;

public interface ILogger
{

	public void Log(string message, ValueTuple<String, Object>[] data) { }

	public void Log(string message, LogEnrichment logEnrichment) { }

	public void LogError(string message, ValueTuple<String, Object>[] data) { }

	public void LogError(string message, LogEnrichment logEnrichment) { }

	public Exception LogError(TException exception, LogEnrichment logEnrichment = null) { }

	public void LogWarning(string message, ValueTuple<String, Object>[] data) { }

	public void LogWarning(string message, LogEnrichment logEnrichment) { }

}

