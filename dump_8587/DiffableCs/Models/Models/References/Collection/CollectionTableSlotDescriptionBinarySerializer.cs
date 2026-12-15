namespace Models.References.Collection;

[Extension]
public static class CollectionTableSlotDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CollectionDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<CollectionDescription>, CollectionDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal CollectionDescription <TryReadLazy>b__2_2(Func<CollectionDescription> value1) { }

		internal void <WriteCollectionTableSlotDescription>b__0_0(IBinaryWriteStream stream1, CollectionDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CollectionDescription> CollectionDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<CollectionDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CollectionDescription>& value1) { }

		internal IReadOnlyList<CollectionDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCollectionTableSlotDescription(IBinaryReadStream stream0, ReadOnlyEnum<CollectionDescription> CollectionDescriptionEnum, ReadOnlyEnum<CollectionTableUpgradeSlotDescription> CollectionTableUpgradeSlotDescriptionEnum, out CollectionTableSlotDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CollectionDescription> CollectionDescriptionEnum, out Lazy<IReadOnlyList`1<CollectionDescription>>& value0) { }

	[Extension]
	public static void WriteCollectionTableSlotDescription(IBinaryWriteStream stream0, CollectionTableSlotDescription value) { }

}

