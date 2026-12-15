namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDuplicateFileCompleteCallbackInternal : MulticastDelegate
{

	public OnDuplicateFileCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DuplicateFileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DuplicateFileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DuplicateFileCallbackInfoInternal data) { }

}

