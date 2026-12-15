namespace Models.References.Cop;

[Extension]
public static class CopEquipDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<InventoryItemWithAmount> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<PocketSlotDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<InventoryItemWithAmount> <>9__0_2; //Field offset: 0x18
		public static Func<Func`1<PocketSlotDescription>, PocketSlotDescription> <>9__2_3; //Field offset: 0x20
		public static Func<InventoryItemWithAmount, InventoryItemWithAmount> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal PocketSlotDescription <TryReadLazy>b__2_3(Func<PocketSlotDescription> key1) { }

		internal InventoryItemWithAmount <TryReadLazy>b__2_4(InventoryItemWithAmount value1) { }

		internal void <WriteCopEquipDescription>b__0_0(IBinaryWriteStream stream1, InventoryItemWithAmount value1) { }

		internal void <WriteCopEquipDescription>b__0_1(IBinaryWriteStream stream1, PocketSlotDescription key1) { }

		internal void <WriteCopEquipDescription>b__0_2(IBinaryWriteStream stream1, InventoryItemWithAmount value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadCopEquipDescription>b__0(IBinaryReadStream stream1, out InventoryItemWithAmount value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<PocketSlotDescription>, InventoryItemWithAmount> temp; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PocketSlotDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out InventoryItemWithAmount value1) { }

		internal IReadOnlyDictionary<PocketSlotDescription, InventoryItemWithAmount> <TryReadLazy>b__2() { }

	}


	[Extension]
	public static bool TryReadCopEquipDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, out CopEquipDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PocketSlotDescription> PocketSlotDescriptionEnum, out Lazy<IReadOnlyDictionary`2<PocketSlotDescription, InventoryItemWithAmount>>& value0) { }

	[Extension]
	public static void WriteCopEquipDescription(IBinaryWriteStream stream0, CopEquipDescription value) { }

}

