namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDestroySessionCallbackInternal : MulticastDelegate
{

	public OnDestroySessionCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DestroySessionCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DestroySessionCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DestroySessionCallbackInfoInternal data) { }

}

