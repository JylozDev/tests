namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinLobbyByIdCallbackInternal : MulticastDelegate
{

	public OnJoinLobbyByIdCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinLobbyByIdCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinLobbyByIdCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinLobbyByIdCallbackInfoInternal data) { }

}

