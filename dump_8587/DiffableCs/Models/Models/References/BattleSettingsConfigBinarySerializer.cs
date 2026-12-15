namespace Models.References;

[Extension]
public static class BattleSettingsConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<BattlePartyFilterDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<BattleSettingsDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<BattlePartyFilterDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<BattleSettingsDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<BattlePartyFilterDescription> <>9__0_4; //Field offset: 0x28
		public static ItemWriteDelegate<BattleSettingsDescription> <>9__0_5; //Field offset: 0x30
		public static ItemWriteDelegate<BattlePartyFilterDescription> <>9__0_6; //Field offset: 0x38
		public static ItemWriteDelegate<BattleSettingsDescription> <>9__0_7; //Field offset: 0x40
		public static Func<Func`1<BattlePartyFilterDescription>, BattlePartyFilterDescription> <>9__2_3; //Field offset: 0x48
		public static Func<Func`1<BattleSettingsDescription>, BattleSettingsDescription> <>9__2_4; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal BattlePartyFilterDescription <TryReadLazy>b__2_3(Func<BattlePartyFilterDescription> key1) { }

		internal BattleSettingsDescription <TryReadLazy>b__2_4(Func<BattleSettingsDescription> value1) { }

		internal void <WriteBattleSettingsConfig>b__0_0(IBinaryWriteStream stream1, BattlePartyFilterDescription key1) { }

		internal void <WriteBattleSettingsConfig>b__0_1(IBinaryWriteStream stream1, BattleSettingsDescription value1) { }

		internal void <WriteBattleSettingsConfig>b__0_2(IBinaryWriteStream stream1, BattlePartyFilterDescription key1) { }

		internal void <WriteBattleSettingsConfig>b__0_3(IBinaryWriteStream stream1, BattleSettingsDescription value1) { }

		internal void <WriteBattleSettingsConfig>b__0_4(IBinaryWriteStream stream1, BattlePartyFilterDescription key1) { }

		internal void <WriteBattleSettingsConfig>b__0_5(IBinaryWriteStream stream1, BattleSettingsDescription value1) { }

		internal void <WriteBattleSettingsConfig>b__0_6(IBinaryWriteStream stream1, BattlePartyFilterDescription key1) { }

		internal void <WriteBattleSettingsConfig>b__0_7(IBinaryWriteStream stream1, BattleSettingsDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilterDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<BattleSettingsDescription> BattleSettingsDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<BattlePartyFilterDescription>, Func`1<BattleSettingsDescription>> temp; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<BattlePartyFilterDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<BattleSettingsDescription>& value1) { }

		internal IReadOnlyDictionary<BattlePartyFilterDescription, BattleSettingsDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	public static bool TryReadBattleSettingsConfig(IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilterDescriptionEnum, ReadOnlyEnum<BattleSettingsDescription> BattleSettingsDescriptionEnum, out BattleSettingsConfig value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<BattlePartyFilterDescription> BattlePartyFilterDescriptionEnum, ReadOnlyEnum<BattleSettingsDescription> BattleSettingsDescriptionEnum, out Lazy<IReadOnlyDictionary`2<BattlePartyFilterDescription, BattleSettingsDescription>>& value0) { }

	[Extension]
	public static void WriteBattleSettingsConfig(IBinaryWriteStream stream0, BattleSettingsConfig value) { }

}

