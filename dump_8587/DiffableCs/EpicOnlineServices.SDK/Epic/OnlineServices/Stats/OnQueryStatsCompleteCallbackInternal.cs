namespace Epic.OnlineServices.Stats;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryStatsCompleteCallbackInternal : MulticastDelegate
{

	public OnQueryStatsCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnQueryStatsCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnQueryStatsCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnQueryStatsCompleteCallbackInfoInternal data) { }

}

