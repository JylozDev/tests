namespace Models.References;

[Extension]
public static class InventoryItemsPriceBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<InventoryItemWithAmount> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteInventoryItemsPrice>b__0_0(IBinaryWriteStream stream1, InventoryItemWithAmount value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadInventoryItemsPrice>b__0(IBinaryReadStream stream1, out InventoryItemWithAmount value1) { }

	}


	[Extension]
	public static bool TryReadInventoryItemsPrice(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out InventoryItemsPrice value0) { }

	[Extension]
	public static void WriteInventoryItemsPrice(IBinaryWriteStream stream0, InventoryItemsPrice value) { }

}

