namespace Epic.OnlineServices.AntiCheatClient;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnMessageToPeerCallbackInternal : MulticastDelegate
{

	public OnMessageToPeerCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnMessageToClientCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnMessageToClientCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnMessageToClientCallbackInfoInternal data) { }

}

