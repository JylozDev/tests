namespace Epic.OnlineServices.AntiCheatServer;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnMessageToClientCallbackInternal : MulticastDelegate
{

	public OnMessageToClientCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnMessageToClientCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnMessageToClientCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnMessageToClientCallbackInfoInternal data) { }

}

