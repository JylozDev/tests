namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAudioOutputStateCallbackInternal : MulticastDelegate
{

	public OnAudioOutputStateCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioOutputStateCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioOutputStateCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AudioOutputStateCallbackInfoInternal data) { }

}

