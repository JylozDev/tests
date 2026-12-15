namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinLobbyCallbackInternal : MulticastDelegate
{

	public OnJoinLobbyCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinLobbyCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinLobbyCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinLobbyCallbackInfoInternal data) { }

}

