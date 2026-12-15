namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryExternalAccountMappingsCallbackInternal : MulticastDelegate
{

	public OnQueryExternalAccountMappingsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryExternalAccountMappingsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryExternalAccountMappingsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryExternalAccountMappingsCallbackInfoInternal data) { }

}

