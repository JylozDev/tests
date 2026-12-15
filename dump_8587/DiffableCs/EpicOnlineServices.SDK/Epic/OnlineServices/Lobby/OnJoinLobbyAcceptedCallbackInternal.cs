namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinLobbyAcceptedCallbackInternal : MulticastDelegate
{

	public OnJoinLobbyAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinLobbyAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinLobbyAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinLobbyAcceptedCallbackInfoInternal data) { }

}

