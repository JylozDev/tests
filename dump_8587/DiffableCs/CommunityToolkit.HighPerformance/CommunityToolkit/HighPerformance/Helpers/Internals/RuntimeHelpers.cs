namespace CommunityToolkit.HighPerformance.Helpers.Internals;

internal static class RuntimeHelpers
{
	private static class TypeInfo
	{
		public static readonly IntPtr ArrayDataByteOffset; //Field offset: 0x0
		public static readonly IntPtr Array2DDataByteOffset; //Field offset: 0x0
		public static readonly IntPtr Array3DDataByteOffset; //Field offset: 0x0

		private static TypeInfo`1() { }

		private static IntPtr MeasureArray2DDataByteOffset() { }

		private static IntPtr MeasureArray3DDataByteOffset() { }

		private static IntPtr MeasureArrayDataByteOffset() { }

	}


	public static int ConvertLength(int length) { }

	[NullableContext(2)]
	public static IntPtr GetArray2DDataByteOffset() { }

	[NullableContext(2)]
	public static IntPtr GetArray3DDataByteOffset() { }

	[NullableContext(2)]
	public static IntPtr GetArrayDataByteOffset() { }

	[NullableContext(1)]
	public static IntPtr GetArrayNativeLength(T[] array) { }

	[NullableContext(1)]
	public static IntPtr GetArrayNativeLength(Array array) { }

}

