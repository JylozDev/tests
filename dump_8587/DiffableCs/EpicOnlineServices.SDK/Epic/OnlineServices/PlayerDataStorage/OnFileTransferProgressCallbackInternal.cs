namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnFileTransferProgressCallbackInternal : MulticastDelegate
{

	public OnFileTransferProgressCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref FileTransferProgressCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref FileTransferProgressCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref FileTransferProgressCallbackInfoInternal data) { }

}

