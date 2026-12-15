namespace Models.Utils.Extensions;

public static class HitTypeExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FieldInfo, Boolean> <>9__2_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Name", null})]
		public static Func<FieldInfo, ValueTuple`2<String, Int32>> <>9__2_1; //Field offset: 0x10
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Name", null})]
		public static Func<ValueTuple`2<String, Int32>, Boolean> <>9__2_2; //Field offset: 0x18
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Name", null})]
		public static Func<ValueTuple`2<String, Int32>, Int32> <>9__2_3; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <GetHitTypeFields>b__2_0(FieldInfo fi) { }

		internal ValueTuple<String, Int32> <GetHitTypeFields>b__2_1(FieldInfo c) { }

		internal bool <GetHitTypeFields>b__2_2(ValueTuple<String, Int32> tuple) { }

		internal int <GetHitTypeFields>b__2_3(ValueTuple<String, Int32> tuple) { }

	}

	private static readonly StringBuilder _sb; //Field offset: 0x0
	private static ValueTuple<String, Int32>[] _hitTypeFields; //Field offset: 0x8

	private static HitTypeExtensions() { }

	public static string ConvertHitTypeToString(int hitType) { }

	public static ValueTuple<String, Int32>[] GetHitTypeFields() { }

}

