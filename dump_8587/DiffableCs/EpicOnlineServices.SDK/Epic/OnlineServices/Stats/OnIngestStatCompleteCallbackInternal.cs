namespace Epic.OnlineServices.Stats;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnIngestStatCompleteCallbackInternal : MulticastDelegate
{

	public OnIngestStatCompleteCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref IngestStatCompleteCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref IngestStatCompleteCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref IngestStatCompleteCallbackInfoInternal data) { }

}

