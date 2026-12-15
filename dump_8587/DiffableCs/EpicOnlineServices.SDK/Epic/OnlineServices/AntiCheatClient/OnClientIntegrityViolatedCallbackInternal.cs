namespace Epic.OnlineServices.AntiCheatClient;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnClientIntegrityViolatedCallbackInternal : MulticastDelegate
{

	public OnClientIntegrityViolatedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientIntegrityViolatedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientIntegrityViolatedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnClientIntegrityViolatedCallbackInfoInternal data) { }

}

