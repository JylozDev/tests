namespace Epic.OnlineServices.RTCData;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDataReceivedCallbackInternal : MulticastDelegate
{

	public OnDataReceivedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DataReceivedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DataReceivedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DataReceivedCallbackInfoInternal data) { }

}

