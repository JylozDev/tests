namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnReadFileCompleteCallbackInternal : MulticastDelegate
{

	public OnReadFileCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ReadFileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ReadFileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref ReadFileCallbackInfoInternal data) { }

}

