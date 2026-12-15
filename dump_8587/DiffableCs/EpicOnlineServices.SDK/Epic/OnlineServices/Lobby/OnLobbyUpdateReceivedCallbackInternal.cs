namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyUpdateReceivedCallbackInternal : MulticastDelegate
{

	public OnLobbyUpdateReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyUpdateReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyUpdateReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyUpdateReceivedCallbackInfoInternal data) { }

}

