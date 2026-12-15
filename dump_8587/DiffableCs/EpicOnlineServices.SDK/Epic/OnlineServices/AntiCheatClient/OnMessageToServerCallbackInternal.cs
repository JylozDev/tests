namespace Epic.OnlineServices.AntiCheatClient;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnMessageToServerCallbackInternal : MulticastDelegate
{

	public OnMessageToServerCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnMessageToServerCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnMessageToServerCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnMessageToServerCallbackInfoInternal data) { }

}

