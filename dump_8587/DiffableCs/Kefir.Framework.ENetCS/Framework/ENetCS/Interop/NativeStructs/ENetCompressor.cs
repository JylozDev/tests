namespace Framework.ENetCS.Interop.NativeStructs;

public struct ENetCompressor
{
	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class CompressCallback : MulticastDelegate
	{

		public CompressCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IntPtr context, IntPtr inBuffers, UIntPtr inBufferCount, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit, AsyncCallback callback, object object) { }

		public override UIntPtr EndInvoke(IAsyncResult result) { }

		public override UIntPtr Invoke(IntPtr context, IntPtr inBuffers, UIntPtr inBufferCount, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class DecompressCallback : MulticastDelegate
	{

		public DecompressCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IntPtr context, IntPtr inData, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit, AsyncCallback callback, object object) { }

		public override UIntPtr EndInvoke(IAsyncResult result) { }

		public override UIntPtr Invoke(IntPtr context, IntPtr inData, UIntPtr inLimit, IntPtr outData, UIntPtr outLimit) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
	internal sealed class DestroyCallback : MulticastDelegate
	{

		public DestroyCallback(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(IntPtr context, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(IntPtr context) { }

	}

	public IntPtr context; //Field offset: 0x0
	public IntPtr compressCallback; //Field offset: 0x8
	public IntPtr decompressCallback; //Field offset: 0x10
	public IntPtr destroyCallback; //Field offset: 0x18

}

