namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public sealed class ReleaseMemoryFunc : MulticastDelegate
{

	public ReleaseMemoryFunc(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IntPtr pointer, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(IntPtr pointer) { }

}

