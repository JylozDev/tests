namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAudioBeforeSendCallbackInternal : MulticastDelegate
{

	public OnAudioBeforeSendCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioBeforeSendCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioBeforeSendCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AudioBeforeSendCallbackInfoInternal data) { }

}

