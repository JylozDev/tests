namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSetOutputDeviceSettingsCallbackInternal : MulticastDelegate
{

	public OnSetOutputDeviceSettingsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnSetOutputDeviceSettingsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnSetOutputDeviceSettingsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnSetOutputDeviceSettingsCallbackInfoInternal data) { }

}

