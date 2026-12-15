namespace Epic.OnlineServices.RTC;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDisconnectedCallbackInternal : MulticastDelegate
{

	public OnDisconnectedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DisconnectedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DisconnectedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DisconnectedCallbackInfoInternal data) { }

}

