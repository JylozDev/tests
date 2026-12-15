namespace Models.References.Trader;

[Extension]
public static class TraderInventoryDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<InventoryItemDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<TierDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<InventoryItemDescription> <>9__0_4; //Field offset: 0x18
		public static ItemWriteDelegate<IReadOnlyList`1<InventoryItemDescription>> <>9__0_2; //Field offset: 0x20
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_3; //Field offset: 0x28
		public static Func<Func`1<InventoryItemDescription>, InventoryItemDescription> <>9__2_2; //Field offset: 0x30
		public static Func<Func`1<TierDescription>, TierDescription> <>9__3_4; //Field offset: 0x38
		public static Func<Func`1<InventoryItemDescription>, InventoryItemDescription> <>9__3_6; //Field offset: 0x40
		public static Func<IReadOnlyList`1<Func`1<InventoryItemDescription>>, IReadOnlyList`1<InventoryItemDescription>> <>9__3_5; //Field offset: 0x48
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__4_2; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal InventoryItemDescription <TryReadLazy>b__2_2(Func<InventoryItemDescription> value1) { }

		internal TierDescription <TryReadLazy>b__3_4(Func<TierDescription> key1) { }

		internal IReadOnlyList<InventoryItemDescription> <TryReadLazy>b__3_5(IReadOnlyList<Func`1<InventoryItemDescription>> value1) { }

		internal InventoryItemDescription <TryReadLazy>b__3_6(Func<InventoryItemDescription> value2) { }

		internal PlayerRoleDescription <TryReadLazy>b__4_2(Func<PlayerRoleDescription> value1) { }

		internal void <WriteTraderInventoryDescription>b__0_0(IBinaryWriteStream stream1, InventoryItemDescription value1) { }

		internal void <WriteTraderInventoryDescription>b__0_1(IBinaryWriteStream stream1, TierDescription key1) { }

		internal void <WriteTraderInventoryDescription>b__0_2(IBinaryWriteStream stream1, IReadOnlyList<InventoryItemDescription> value1) { }

		internal void <WriteTraderInventoryDescription>b__0_3(IBinaryWriteStream stream1, PlayerRoleDescription value1) { }

		internal void <WriteTraderInventoryDescription>b__0_4(IBinaryWriteStream stream2, InventoryItemDescription value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<InventoryItemDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<InventoryItemDescription>& value1) { }

		internal IReadOnlyList<InventoryItemDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<TierDescription> TierDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<TierDescription>, IReadOnlyList`1<Func`1<InventoryItemDescription>>> temp; //Field offset: 0x20
		public ItemReadDelegate<Func`1<InventoryItemDescription>> <>9__3; //Field offset: 0x28

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<TierDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out IReadOnlyList<Func`1<InventoryItemDescription>>& value1) { }

		internal IReadOnlyDictionary<TierDescription, IReadOnlyList`1<InventoryItemDescription>> <TryReadLazy>b__2() { }

		internal bool <TryReadLazy>b__3(IBinaryReadStream stream2, out Func<InventoryItemDescription>& value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum; //Field offset: 0x10
		public HashSet<Func`1<PlayerRoleDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& value1) { }

		internal HashSet<PlayerRoleDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out Lazy<IReadOnlyList`1<InventoryItemDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out Lazy<IReadOnlyDictionary`2<TierDescription, IReadOnlyList`1<InventoryItemDescription>>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<HashSet`1<PlayerRoleDescription>>& value0) { }

	[Extension]
	public static bool TryReadTraderInventoryDescription(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out TraderInventoryDescription value0) { }

	[Extension]
	public static void WriteTraderInventoryDescription(IBinaryWriteStream stream0, TraderInventoryDescription value) { }

}

