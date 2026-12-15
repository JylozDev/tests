namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnWriteFileCompleteCallbackInternal : MulticastDelegate
{

	public OnWriteFileCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref WriteFileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref WriteFileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref WriteFileCallbackInfoInternal data) { }

}

