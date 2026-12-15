namespace Epic.OnlineServices.Reports;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendPlayerBehaviorReportCompleteCallbackInternal : MulticastDelegate
{

	public OnSendPlayerBehaviorReportCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data) { }

}

