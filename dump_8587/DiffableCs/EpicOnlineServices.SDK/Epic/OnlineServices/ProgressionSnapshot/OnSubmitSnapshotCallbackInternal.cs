namespace Epic.OnlineServices.ProgressionSnapshot;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSubmitSnapshotCallbackInternal : MulticastDelegate
{

	public OnSubmitSnapshotCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SubmitSnapshotCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SubmitSnapshotCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SubmitSnapshotCallbackInfoInternal data) { }

}

