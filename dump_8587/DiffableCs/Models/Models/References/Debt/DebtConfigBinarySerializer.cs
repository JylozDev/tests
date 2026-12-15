namespace Models.References.Debt;

[Extension]
public static class DebtConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<DebtRewardItemDescription> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteDebtConfig>b__0_0(IBinaryWriteStream stream1, DebtRewardItemDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadDebtConfig>b__0(IBinaryReadStream stream1, out DebtRewardItemDescription value1) { }

	}


	[Extension]
	public static bool TryReadDebtConfig(IBinaryReadStream stream0, ReadOnlyEnum<CharacterBodyDescription> CharacterBodyDescriptionEnum, ReadOnlyEnum<CharacterFBodyDescription> CharacterFBodyDescriptionEnum, ReadOnlyEnum<TutorialStepDescription> TutorialStepDescriptionEnum, out DebtConfig value0) { }

	[Extension]
	public static void WriteDebtConfig(IBinaryWriteStream stream0, DebtConfig value) { }

}

