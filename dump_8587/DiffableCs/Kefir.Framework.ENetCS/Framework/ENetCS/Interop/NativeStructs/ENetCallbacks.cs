namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetCallbacks
{
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class FreeCallback : MulticastDelegate
	{

		public FreeCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IntPtr memory, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(IntPtr memory) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class MallocCallback : MulticastDelegate
	{

		public MallocCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(UIntPtr size, AsyncCallback callback, object object) { }

		public override IntPtr EndInvoke(IAsyncResult result) { }

		public override IntPtr Invoke(UIntPtr size) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class NoMemoryCallback : MulticastDelegate
	{

		public NoMemoryCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	public IntPtr mallocCallback; //Field offset: 0x0
	public IntPtr freeCallback; //Field offset: 0x8
	public IntPtr noMemoryCallback; //Field offset: 0x10

}

