namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLeaveLobbyCallbackInternal : MulticastDelegate
{

	public OnLeaveLobbyCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveLobbyCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveLobbyCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LeaveLobbyCallbackInfoInternal data) { }

}

