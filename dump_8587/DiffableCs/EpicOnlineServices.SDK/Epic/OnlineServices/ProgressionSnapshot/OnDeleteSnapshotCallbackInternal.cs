namespace Epic.OnlineServices.ProgressionSnapshot;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnDeleteSnapshotCallbackInternal : MulticastDelegate
{

	public OnDeleteSnapshotCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteSnapshotCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteSnapshotCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref DeleteSnapshotCallbackInfoInternal data) { }

}

