namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCreateLobbyCallbackInternal : MulticastDelegate
{

	public OnCreateLobbyCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CreateLobbyCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CreateLobbyCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CreateLobbyCallbackInfoInternal data) { }

}

