namespace Models.References.Battle;

[Extension]
public static class PlayerRoleDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Int64> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<UserTargetBattleDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<UserTargetBattleDescription> <>9__0_2; //Field offset: 0x18
		public static ItemReadDelegate<Int64> <>9__1_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadPlayerRoleDescription>b__1_0(IBinaryReadStream stream1, out long value1) { }

		internal void <WritePlayerRoleDescription>b__0_0(IBinaryWriteStream stream1, long value1) { }

		internal void <WritePlayerRoleDescription>b__0_1(IBinaryWriteStream stream1, UserTargetBattleDescription value1) { }

		internal void <WritePlayerRoleDescription>b__0_2(IBinaryWriteStream stream1, UserTargetBattleDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadPlayerRoleDescription>b__1(IBinaryReadStream stream1, out UserTargetBattleDescription value1) { }

		internal bool <TryReadPlayerRoleDescription>b__2(IBinaryReadStream stream1, out UserTargetBattleDescription value1) { }

	}


	[Extension]
	public static bool TryReadPlayerRoleDescription(IBinaryReadStream stream0, ReadOnlyEnum<UserTargetBattleDescription> UserTargetBattleDescriptionEnum, out PlayerRoleDescription value0) { }

	[Extension]
	public static void WritePlayerRoleDescription(IBinaryWriteStream stream0, PlayerRoleDescription value) { }

}

