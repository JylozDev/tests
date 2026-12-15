namespace Epic.OnlineServices.AntiCheatServer;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnClientActionRequiredCallbackInternal : MulticastDelegate
{

	public OnClientActionRequiredCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnClientActionRequiredCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnClientActionRequiredCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnClientActionRequiredCallbackInfoInternal data) { }

}

