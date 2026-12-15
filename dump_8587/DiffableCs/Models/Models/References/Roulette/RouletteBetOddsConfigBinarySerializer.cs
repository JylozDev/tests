namespace Models.References.Roulette;

[Extension]
public static class RouletteBetOddsConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RouletteBetType> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<RouletteBetType> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<Int32> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRouletteBetOddsConfig>b__1_0(IBinaryReadStream stream1, out RouletteBetType key1) { }

		internal bool <TryReadRouletteBetOddsConfig>b__1_1(IBinaryReadStream stream1, out int value1) { }

		internal void <WriteRouletteBetOddsConfig>b__0_0(IBinaryWriteStream stream1, RouletteBetType key1) { }

		internal void <WriteRouletteBetOddsConfig>b__0_1(IBinaryWriteStream stream1, int value1) { }

	}


	[Extension]
	public static bool TryReadRouletteBetOddsConfig(IBinaryReadStream stream0, out RouletteBetOddsConfig value0) { }

	[Extension]
	public static void WriteRouletteBetOddsConfig(IBinaryWriteStream stream0, RouletteBetOddsConfig value) { }

}

