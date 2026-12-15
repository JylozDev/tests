namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryOwnershipCallbackInternal : MulticastDelegate
{

	public OnQueryOwnershipCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryOwnershipCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryOwnershipCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryOwnershipCallbackInfoInternal data) { }

}

