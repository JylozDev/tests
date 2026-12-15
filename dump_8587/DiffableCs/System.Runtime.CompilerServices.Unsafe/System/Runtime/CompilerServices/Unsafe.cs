namespace System.Runtime.CompilerServices;

public static class Unsafe
{

	[NonVersionable]
	public static T Add(ref T source, int elementOffset) { }

	[NonVersionable]
	public static T Add(ref T source, IntPtr elementOffset) { }

	[NonVersionable]
	public static T AddByteOffset(ref T source, IntPtr byteOffset) { }

	public static T AddByteOffset(ref T source, UIntPtr byteOffset) { }

	[NonVersionable]
	public static bool AreSame(ref T left, ref T right) { }

	[NonVersionable]
	public static T As(object o) { }

	[NonVersionable]
	public static TTo As(ref TFrom source) { }

	[NonVersionable]
	public static Void* AsPointer(ref T value) { }

	[NonVersionable]
	public static T AsRef(Void* source) { }

	[NonVersionable]
	public static T AsRef(ref T source) { }

	[NonVersionable]
	public static IntPtr ByteOffset(ref T origin, ref T target) { }

	[NonVersionable]
	public static void CopyBlockUnaligned(Void* destination, Void* source, uint byteCount) { }

	[NonVersionable]
	public static bool IsAddressLessThan(ref T left, ref T right) { }

	[NonVersionable]
	public static bool IsNullRef(ref T source) { }

	[NonVersionable]
	public static T NullRef() { }

	[NonVersionable]
	public static T ReadUnaligned(ref byte source) { }

	[NonVersionable]
	public static T Unbox(object box) { }

	[NonVersionable]
	public static void WriteUnaligned(ref byte destination, T value) { }

}

