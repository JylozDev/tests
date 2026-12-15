namespace Epic.OnlineServices.Platform;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public sealed class ReallocateMemoryFunc : MulticastDelegate
{

	public ReallocateMemoryFunc(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IntPtr pointer, UIntPtr sizeInBytes, UIntPtr alignment, AsyncCallback callback, object object) { }

	public override IntPtr EndInvoke(IAsyncResult result) { }

	public override IntPtr Invoke(IntPtr pointer, UIntPtr sizeInBytes, UIntPtr alignment) { }

}

