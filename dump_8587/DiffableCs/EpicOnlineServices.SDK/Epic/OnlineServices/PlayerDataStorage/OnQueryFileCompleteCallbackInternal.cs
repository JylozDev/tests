namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryFileCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryFileCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryFileCallbackInfoInternal data) { }

}

