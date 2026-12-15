namespace Epic.OnlineServices.Logging;

public sealed class LogMessageFunc : MulticastDelegate
{

	public LogMessageFunc(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LogMessage message, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LogMessage message, IAsyncResult result) { }

	public override void Invoke(ref LogMessage message) { }

}

