namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryEntitlementsCallbackInternal : MulticastDelegate
{

	public OnQueryEntitlementsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryEntitlementsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryEntitlementsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryEntitlementsCallbackInfoInternal data) { }

}

