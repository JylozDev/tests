namespace Models.References.WeightItems;

[Extension]
public static class WeightItemsBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		public static ItemWriteDelegate<WeightItem`1<T>> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal void <WriteWeightItems>b__0_0(IBinaryWriteStream stream1, WeightItem<T> value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<T> TEnum; //Field offset: 0x0

		public <>c__DisplayClass1_0`1() { }

		internal bool <TryReadWeightItems>b__0(IBinaryReadStream stream1, out WeightItem<T>& value1) { }

	}


	[Extension]
	public static bool TryReadWeightItems(IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out WeightItems<T>& value0) { }

	[Extension]
	public static void WriteWeightItems(IBinaryWriteStream stream0, WeightItems<T> value) { }

}

