namespace Utils.CustomLoggers;

public class CustomLogHandler : ILogHandler
{
	private readonly int _mainThreadId; //Field offset: 0x10
	private readonly ILogHandler _defaultHandler; //Field offset: 0x18

	public CustomLogHandler(ILogHandler defaultHandler) { }

	public override void LogException(Exception exception, object context) { }

	public override void LogFormat(LogType logType, object context, string format, Object[] args) { }

}

