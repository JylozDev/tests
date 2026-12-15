namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryEntitlementTokenCallbackInternal : MulticastDelegate
{

	public OnQueryEntitlementTokenCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryEntitlementTokenCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryEntitlementTokenCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryEntitlementTokenCallbackInfoInternal data) { }

}

