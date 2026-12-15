namespace Models.Utils.Extensions;

public static class SurfaceTypeExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, Boolean> <>9__2_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Name", null})]
		public static Func<FieldInfo, ValueTuple`2<String, Byte>> <>9__2_1; //Field offset: 0x10
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Name", null})]
		public static Func<ValueTuple`2<String, Byte>, Byte> <>9__2_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <GetSurfaceTypeFields>b__2_0(FieldInfo fi) { }

		internal ValueTuple<String, Byte> <GetSurfaceTypeFields>b__2_1(FieldInfo c) { }

		internal byte <GetSurfaceTypeFields>b__2_2(ValueTuple<String, Byte> tuple) { }

	}

	private static readonly StringBuilder _sb; //Field offset: 0x0
	private static ValueTuple<String, Byte>[] _surfaceTypeFields; //Field offset: 0x8

	private static SurfaceTypeExtensions() { }

	public static string ConvertSurfaceTypeToString(byte surfaceType) { }

	public static ValueTuple<String, Byte>[] GetSurfaceTypeFields() { }

}

