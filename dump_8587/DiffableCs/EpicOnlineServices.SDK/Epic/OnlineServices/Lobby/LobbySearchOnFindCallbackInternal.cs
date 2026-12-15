namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class LobbySearchOnFindCallbackInternal : MulticastDelegate
{

	public LobbySearchOnFindCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LobbySearchFindCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LobbySearchFindCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LobbySearchFindCallbackInfoInternal data) { }

}

