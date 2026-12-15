namespace Epic.OnlineServices.Presence;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryPresenceCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryPresenceCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryPresenceCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryPresenceCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryPresenceCallbackInfoInternal data) { }

}

