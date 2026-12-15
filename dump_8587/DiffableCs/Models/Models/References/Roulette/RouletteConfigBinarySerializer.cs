namespace Models.References.Roulette;

[Extension]
public static class RouletteConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RouletteChipDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<RouletteChipDescription>, RouletteChipDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal RouletteChipDescription <TryReadLazy>b__2_2(Func<RouletteChipDescription> value1) { }

		internal void <WriteRouletteConfig>b__0_0(IBinaryWriteStream stream1, RouletteChipDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<RouletteChipDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<RouletteChipDescription>& value1) { }

		internal IReadOnlyList<RouletteChipDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptionEnum, out Lazy<IReadOnlyList`1<RouletteChipDescription>>& value0) { }

	[Extension]
	public static bool TryReadRouletteConfig(IBinaryReadStream stream0, ReadOnlyEnum<RouletteChipDescription> RouletteChipDescriptionEnum, ReadOnlyEnum<RoulettePhaseDescription> RoulettePhaseDescriptionEnum, out RouletteConfig value0) { }

	[Extension]
	public static void WriteRouletteConfig(IBinaryWriteStream stream0, RouletteConfig value) { }

}

