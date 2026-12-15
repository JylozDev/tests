namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLeaveLobbyRequestedCallbackInternal : MulticastDelegate
{

	public OnLeaveLobbyRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LeaveLobbyRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LeaveLobbyRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LeaveLobbyRequestedCallbackInfoInternal data) { }

}

