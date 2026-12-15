namespace Epic.OnlineServices.PlayerDataStorage;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDeleteCacheCompleteCallbackInternal : MulticastDelegate
{

	public OnDeleteCacheCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteCacheCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteCacheCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DeleteCacheCallbackInfoInternal data) { }

}

