namespace Epic.OnlineServices.Logging;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class LogMessageFuncInternal : MulticastDelegate
{

	public LogMessageFuncInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LogMessageInternal message, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LogMessageInternal message, IAsyncResult result) { }

	public override void Invoke(ref LogMessageInternal message) { }

}

