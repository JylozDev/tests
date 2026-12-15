namespace Epic.OnlineServices.Presence;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class SetPresenceCompleteCallbackInternal : MulticastDelegate
{

	public SetPresenceCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SetPresenceCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SetPresenceCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SetPresenceCallbackInfoInternal data) { }

}

