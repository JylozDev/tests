namespace Models.References.Collection;

[Extension]
public static class CollectionTableDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCollectionTableDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal void <WriteCollectionTableDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

	}


	[Extension]
	public static bool TryReadCollectionTableDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionTableDescription value0) { }

	[Extension]
	public static void WriteCollectionTableDescription(IBinaryWriteStream stream0, CollectionTableDescription value) { }

}

