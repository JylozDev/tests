namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyMemberStatusReceivedCallbackInternal : MulticastDelegate
{

	public OnLobbyMemberStatusReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyMemberStatusReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyMemberStatusReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyMemberStatusReceivedCallbackInfoInternal data) { }

}

