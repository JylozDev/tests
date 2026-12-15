namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnMemoryMonitorCallbackInternal : MulticastDelegate
{

	public OnMemoryMonitorCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref MemoryMonitorCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref MemoryMonitorCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref MemoryMonitorCallbackInfoInternal data) { }

}

