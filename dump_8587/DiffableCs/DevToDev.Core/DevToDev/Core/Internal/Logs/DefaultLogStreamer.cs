namespace DevToDev.Core.Internal.Logs;

internal sealed class DefaultLogStreamer : ILogStreamer
{

	public DefaultLogStreamer() { }

	public override string Formatting(ELogLevel logLevel, string message) { }

	public override void WriteLine(ELogLevel logLevel, string message) { }

}

