namespace Epic.OnlineServices.AntiCheatClient;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPeerAuthStatusChangedCallbackInternal : MulticastDelegate
{

	public OnPeerAuthStatusChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientAuthStatusChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientAuthStatusChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnClientAuthStatusChangedCallbackInfoInternal data) { }

}

