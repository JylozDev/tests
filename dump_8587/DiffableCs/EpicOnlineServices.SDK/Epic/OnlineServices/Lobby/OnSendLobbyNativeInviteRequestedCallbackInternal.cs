namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendLobbyNativeInviteRequestedCallbackInternal : MulticastDelegate
{

	public OnSendLobbyNativeInviteRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendLobbyNativeInviteRequestedCallbackInfoInternal data) { }

}

