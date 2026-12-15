namespace Models.References.Storage;

[Extension]
public static class StorageDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadStorageDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal void <WriteStorageDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

	}


	[Extension]
	public static bool TryReadStorageDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryCellsSizeDescription> InventoryCellsSizeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out StorageDescription value0) { }

	[Extension]
	public static void WriteStorageDescription(IBinaryWriteStream stream0, StorageDescription value) { }

}

