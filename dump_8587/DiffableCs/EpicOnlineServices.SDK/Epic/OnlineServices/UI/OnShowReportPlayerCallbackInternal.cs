namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnShowReportPlayerCallbackInternal : MulticastDelegate
{

	public OnShowReportPlayerCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnShowReportPlayerCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnShowReportPlayerCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnShowReportPlayerCallbackInfoInternal data) { }

}

