namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public sealed class AllocateMemoryFunc : MulticastDelegate
{

	public AllocateMemoryFunc(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(UIntPtr sizeInBytes, UIntPtr alignment, AsyncCallback callback, object object) { }

	public override IntPtr EndInvoke(IAsyncResult result) { }

	public override IntPtr Invoke(UIntPtr sizeInBytes, UIntPtr alignment) { }

}

