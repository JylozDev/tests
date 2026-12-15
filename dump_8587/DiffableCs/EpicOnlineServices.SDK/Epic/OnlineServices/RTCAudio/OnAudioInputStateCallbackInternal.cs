namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAudioInputStateCallbackInternal : MulticastDelegate
{

	public OnAudioInputStateCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioInputStateCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioInputStateCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AudioInputStateCallbackInfoInternal data) { }

}

