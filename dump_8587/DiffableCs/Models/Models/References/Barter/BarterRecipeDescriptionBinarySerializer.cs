namespace Models.References.Barter;

[Extension]
public static class BarterRecipeDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<InventoryItemDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<Int32> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<InventoryItemDescription>, InventoryItemDescription> <>9__2_3; //Field offset: 0x20
		public static Func<Int32, Int32> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out int value1) { }

		internal InventoryItemDescription <TryReadLazy>b__2_3(Func<InventoryItemDescription> key1) { }

		internal int <TryReadLazy>b__2_4(int value1) { }

		internal void <WriteBarterRecipeDescription>b__0_0(IBinaryWriteStream stream1, InventoryItemDescription key1) { }

		internal void <WriteBarterRecipeDescription>b__0_1(IBinaryWriteStream stream1, int value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<InventoryItemDescription>, Int32> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<InventoryItemDescription>& key1) { }

		internal IReadOnlyDictionary<InventoryItemDescription, Int32> <TryReadLazy>b__2() { }

	}


	[Extension]
	public static bool TryReadBarterRecipeDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out BarterRecipeDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyDictionary`2<InventoryItemDescription, Int32>>& value0) { }

	[Extension]
	public static void WriteBarterRecipeDescription(IBinaryWriteStream stream0, BarterRecipeDescription value) { }

}

