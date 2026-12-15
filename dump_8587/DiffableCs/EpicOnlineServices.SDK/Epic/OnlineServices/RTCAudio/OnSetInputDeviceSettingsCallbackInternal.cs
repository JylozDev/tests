namespace Epic.OnlineServices.RTCAudio;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSetInputDeviceSettingsCallbackInternal : MulticastDelegate
{

	public OnSetInputDeviceSettingsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnSetInputDeviceSettingsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnSetInputDeviceSettingsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnSetInputDeviceSettingsCallbackInfoInternal data) { }

}

