namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDisplaySettingsUpdatedCallbackInternal : MulticastDelegate
{

	public OnDisplaySettingsUpdatedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnDisplaySettingsUpdatedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnDisplaySettingsUpdatedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnDisplaySettingsUpdatedCallbackInfoInternal data) { }

}

