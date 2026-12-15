namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryInvitesCallbackInternal : MulticastDelegate
{

	public OnQueryInvitesCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryInvitesCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryInvitesCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryInvitesCallbackInfoInternal data) { }

}

