namespace Models.References.Cop;

[Extension]
public static class CopConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CopDefaultPresetStage> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CopPresetDescription> <>9__0_1; //Field offset: 0x10
		public static Func<Func`1<CopPresetDescription>, CopPresetDescription> <>9__2_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal CopPresetDescription <TryReadLazy>b__2_2(Func<CopPresetDescription> value1) { }

		internal void <WriteCopConfig>b__0_0(IBinaryWriteStream stream1, CopDefaultPresetStage value1) { }

		internal void <WriteCopConfig>b__0_1(IBinaryWriteStream stream1, CopPresetDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadCopConfig>b__0(IBinaryReadStream stream1, out CopDefaultPresetStage value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum; //Field offset: 0x10
		public HashSet<Func`1<CopPresetDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CopPresetDescription>& value1) { }

		internal HashSet<CopPresetDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCopConfig(IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CopConfig value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, out Lazy<HashSet`1<CopPresetDescription>>& value0) { }

	[Extension]
	public static void WriteCopConfig(IBinaryWriteStream stream0, CopConfig value) { }

}

