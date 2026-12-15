namespace Models.References.BattlePartyMode;

[Extension]
public static class BattlePartyFilterDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Func`1<BattlePartyModeDescription>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteBattlePartyFilterDescription>b__0_0(IBinaryWriteStream stream1, Func<BattlePartyModeDescription> value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<BattlePartyModeDescription> BattlePartyModeDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadBattlePartyFilterDescription>b__0(IBinaryReadStream stream1, out Func<BattlePartyModeDescription>& value1) { }

	}


	[Extension]
	public static bool TryReadBattlePartyFilterDescription(IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyModeDescription> BattlePartyModeDescriptionEnum, out BattlePartyFilterDescription value0) { }

	[Extension]
	public static void WriteBattlePartyFilterDescription(IBinaryWriteStream stream0, BattlePartyFilterDescription value) { }

}

