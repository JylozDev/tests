namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnReadFileDataCallbackInternal : MulticastDelegate
{

	public OnReadFileDataCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ReadFileDataCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override ReadResult EndInvoke(ref ReadFileDataCallbackInfoInternal data, IAsyncResult result) { }

	public override ReadResult Invoke(ref ReadFileDataCallbackInfoInternal data) { }

}

