namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateLobbyCallbackInternal : MulticastDelegate
{

	public OnUpdateLobbyCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateLobbyCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateLobbyCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateLobbyCallbackInfoInternal data) { }

}

