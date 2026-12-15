namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLobbyMemberUpdateReceivedCallbackInternal : MulticastDelegate
{

	public OnLobbyMemberUpdateReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbyMemberUpdateReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbyMemberUpdateReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbyMemberUpdateReceivedCallbackInfoInternal data) { }

}

