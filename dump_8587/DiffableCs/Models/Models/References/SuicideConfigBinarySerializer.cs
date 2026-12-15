namespace Models.References;

[Extension]
public static class SuicideConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<UserTargetBattleDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<UserTargetBattleDescription>, UserTargetBattleDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal UserTargetBattleDescription <TryReadLazy>b__2_2(Func<UserTargetBattleDescription> value1) { }

		internal void <WriteSuicideConfig>b__0_0(IBinaryWriteStream stream1, UserTargetBattleDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<UserTargetBattleDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<UserTargetBattleDescription>& value1) { }

		internal IReadOnlyList<UserTargetBattleDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out Lazy<IReadOnlyList`1<UserTargetBattleDescription>>& value0) { }

	[Extension]
	public static bool TryReadSuicideConfig(IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out SuicideConfig value0) { }

	[Extension]
	public static void WriteSuicideConfig(IBinaryWriteStream stream0, SuicideConfig value) { }

}

