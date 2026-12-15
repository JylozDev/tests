namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDeleteFileCompleteCallbackInternal : MulticastDelegate
{

	public OnDeleteFileCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteFileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteFileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DeleteFileCallbackInfoInternal data) { }

}

