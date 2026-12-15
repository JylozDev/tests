namespace Models.References.Realm;

[Extension]
public static class SectorParamsBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SettlementDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<LocationDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<SettlementDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<SettlementBuildingDescription> <>9__0_4; //Field offset: 0x20
		public static ItemWriteDelegate<IReadOnlyList`1<SettlementBuildingDescription>> <>9__0_3; //Field offset: 0x28
		public static Func<Func`1<SettlementDescription>, SettlementDescription> <>9__2_3; //Field offset: 0x30
		public static Func<Func`1<LocationDescription>, LocationDescription> <>9__2_4; //Field offset: 0x38
		public static Func<Func`1<SettlementDescription>, SettlementDescription> <>9__3_4; //Field offset: 0x40
		public static Func<Func`1<SettlementBuildingDescription>, SettlementBuildingDescription> <>9__3_6; //Field offset: 0x48
		public static Func<IReadOnlyList`1<Func`1<SettlementBuildingDescription>>, IReadOnlyList`1<SettlementBuildingDescription>> <>9__3_5; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal SettlementDescription <TryReadLazy>b__2_3(Func<SettlementDescription> key1) { }

		internal LocationDescription <TryReadLazy>b__2_4(Func<LocationDescription> value1) { }

		internal SettlementDescription <TryReadLazy>b__3_4(Func<SettlementDescription> key1) { }

		internal IReadOnlyList<SettlementBuildingDescription> <TryReadLazy>b__3_5(IReadOnlyList<Func`1<SettlementBuildingDescription>> value1) { }

		internal SettlementBuildingDescription <TryReadLazy>b__3_6(Func<SettlementBuildingDescription> value2) { }

		internal void <WriteSectorParams>b__0_0(IBinaryWriteStream stream1, SettlementDescription key1) { }

		internal void <WriteSectorParams>b__0_1(IBinaryWriteStream stream1, LocationDescription value1) { }

		internal void <WriteSectorParams>b__0_2(IBinaryWriteStream stream1, SettlementDescription key1) { }

		internal void <WriteSectorParams>b__0_3(IBinaryWriteStream stream1, IReadOnlyList<SettlementBuildingDescription> value1) { }

		internal void <WriteSectorParams>b__0_4(IBinaryWriteStream stream2, SettlementBuildingDescription value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<LocationDescription> LocationDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<SettlementDescription>, Func`1<LocationDescription>> temp; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SettlementDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<LocationDescription>& value1) { }

		internal IReadOnlyDictionary<SettlementDescription, LocationDescription> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<SettlementDescription>, IReadOnlyList`1<Func`1<SettlementBuildingDescription>>> temp; //Field offset: 0x20
		public ItemReadDelegate<Func`1<SettlementBuildingDescription>> <>9__3; //Field offset: 0x28

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SettlementDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out IReadOnlyList<Func`1<SettlementBuildingDescription>>& value1) { }

		internal IReadOnlyDictionary<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>> <TryReadLazy>b__2() { }

		internal bool <TryReadLazy>b__3(IBinaryReadStream stream2, out Func<SettlementBuildingDescription>& value2) { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SettlementDescription, LocationDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SettlementDescription, IReadOnlyList`1<SettlementBuildingDescription>>>& value0) { }

	[Extension]
	public static bool TryReadSectorParams(IBinaryReadStream stream0, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out SectorParams value0) { }

	[Extension]
	public static void WriteSectorParams(IBinaryWriteStream stream0, SectorParams value) { }

}

