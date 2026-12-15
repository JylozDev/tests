namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnAudioDevicesChangedCallbackInternal : MulticastDelegate
{

	public OnAudioDevicesChangedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref AudioDevicesChangedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref AudioDevicesChangedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref AudioDevicesChangedCallbackInfoInternal data) { }

}

