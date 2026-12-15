namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDestroyLobbyCallbackInternal : MulticastDelegate
{

	public OnDestroyLobbyCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DestroyLobbyCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DestroyLobbyCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DestroyLobbyCallbackInfoInternal data) { }

}

