namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUnregisterPlayersCallbackInternal : MulticastDelegate
{

	public OnUnregisterPlayersCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UnregisterPlayersCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UnregisterPlayersCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UnregisterPlayersCallbackInfoInternal data) { }

}

