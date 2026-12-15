namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryOwnershipTokenCallbackInternal : MulticastDelegate
{

	public OnQueryOwnershipTokenCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryOwnershipTokenCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryOwnershipTokenCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryOwnershipTokenCallbackInfoInternal data) { }

}

