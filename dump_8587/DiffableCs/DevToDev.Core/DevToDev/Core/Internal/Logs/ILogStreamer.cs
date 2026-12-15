namespace DevToDev.Core.Internal.Logs;

internal interface ILogStreamer
{

	public string Formatting(ELogLevel logLevel, string message) { }

	public void WriteLine(ELogLevel logLevel, string message) { }

}

