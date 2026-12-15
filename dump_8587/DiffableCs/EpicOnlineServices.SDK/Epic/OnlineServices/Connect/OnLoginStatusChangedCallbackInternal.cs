namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLoginStatusChangedCallbackInternal : MulticastDelegate
{

	public OnLoginStatusChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LoginStatusChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LoginStatusChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LoginStatusChangedCallbackInfoInternal data) { }

}

