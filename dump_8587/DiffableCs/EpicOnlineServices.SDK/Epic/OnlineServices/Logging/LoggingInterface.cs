namespace Epic.OnlineServices.Logging;

public sealed class LoggingInterface
{

	public LoggingInterface() { }

	public static Result SetCallback(LogMessageFunc callback) { }

	public static Result SetLogLevel(LogCategory logCategory, LogLevel logLevel) { }

}

