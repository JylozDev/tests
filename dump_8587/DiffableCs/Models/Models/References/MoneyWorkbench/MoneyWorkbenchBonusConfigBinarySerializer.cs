namespace Models.References.MoneyWorkbench;

[Extension]
public static class MoneyWorkbenchBonusConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<MoneyWorkbenchBonusEntry> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<MoneyWorkbenchBonusEntry> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadMoneyWorkbenchBonusConfig>b__1_0(IBinaryReadStream stream1, out MoneyWorkbenchBonusEntry value1) { }

		internal void <WriteMoneyWorkbenchBonusConfig>b__0_0(IBinaryWriteStream stream1, MoneyWorkbenchBonusEntry value1) { }

	}


	[Extension]
	public static bool TryReadMoneyWorkbenchBonusConfig(IBinaryReadStream stream0, out MoneyWorkbenchBonusConfig value0) { }

	[Extension]
	public static void WriteMoneyWorkbenchBonusConfig(IBinaryWriteStream stream0, MoneyWorkbenchBonusConfig value) { }

}

