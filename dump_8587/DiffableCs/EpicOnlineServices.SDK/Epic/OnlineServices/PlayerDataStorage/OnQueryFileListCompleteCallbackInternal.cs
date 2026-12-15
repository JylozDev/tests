namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryFileListCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryFileListCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFileListCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFileListCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryFileListCallbackInfoInternal data) { }

}

