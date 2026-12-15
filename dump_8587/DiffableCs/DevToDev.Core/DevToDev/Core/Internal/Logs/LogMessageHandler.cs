namespace DevToDev.Core.Internal.Logs;

internal sealed class LogMessageHandler : MulticastDelegate
{

	public LogMessageHandler(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ELogLevel logLevel, object sender, string message, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(ELogLevel logLevel, object sender, string message) { }

}

