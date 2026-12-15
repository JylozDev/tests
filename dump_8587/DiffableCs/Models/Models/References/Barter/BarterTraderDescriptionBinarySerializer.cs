namespace Models.References.Barter;

[Extension]
public static class BarterTraderDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<BarterRecipeDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<BarterRecipeDescription>, BarterRecipeDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal BarterRecipeDescription <TryReadLazy>b__2_2(Func<BarterRecipeDescription> value1) { }

		internal void <WriteBarterTraderDescription>b__0_0(IBinaryWriteStream stream1, BarterRecipeDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<BarterRecipeDescription> BarterRecipeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<BarterRecipeDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<BarterRecipeDescription>& value1) { }

		internal IReadOnlyList<BarterRecipeDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadBarterTraderDescription(IBinaryReadStream stream0, ReadOnlyEnum<BarterRecipeDescription> BarterRecipeDescriptionEnum, out BarterTraderDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<BarterRecipeDescription> BarterRecipeDescriptionEnum, out Lazy<IReadOnlyList`1<BarterRecipeDescription>>& value0) { }

	[Extension]
	public static void WriteBarterTraderDescription(IBinaryWriteStream stream0, BarterTraderDescription value) { }

}

