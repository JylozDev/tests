namespace Models.References.Collection;

[Extension]
public static class CollectionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CollectionRequiredItem> <>9__0_0; //Field offset: 0x8
		public static Func<CollectionRequiredItem, CollectionRequiredItem> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CollectionRequiredItem <TryReadLazy>b__2_2(CollectionRequiredItem value1) { }

		internal void <WriteCollectionDescription>b__0_0(IBinaryWriteStream stream1, CollectionRequiredItem value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<CollectionRequiredItem> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out CollectionRequiredItem value1) { }

		internal IReadOnlyList<CollectionRequiredItem> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCollectionDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CollectionDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyList`1<CollectionRequiredItem>>& value0) { }

	[Extension]
	public static void WriteCollectionDescription(IBinaryWriteStream stream0, CollectionDescription value) { }

}

