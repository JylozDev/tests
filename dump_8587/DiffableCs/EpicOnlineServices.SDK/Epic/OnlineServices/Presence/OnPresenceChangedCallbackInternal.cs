namespace Epic.OnlineServices.Presence;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnPresenceChangedCallbackInternal : MulticastDelegate
{

	public OnPresenceChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref PresenceChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref PresenceChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref PresenceChangedCallbackInfoInternal data) { }

}

