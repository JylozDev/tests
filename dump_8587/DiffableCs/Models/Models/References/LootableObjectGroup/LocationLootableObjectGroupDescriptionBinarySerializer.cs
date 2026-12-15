namespace Models.References.LootableObjectGroup;

[Extension]
public static class LocationLootableObjectGroupDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationHideObjectDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<LocationLootNodeDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<StaticLootObjectDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<RandomLootObjectDescription> <>9__0_3; //Field offset: 0x20
		public static Func<Func`1<LocationHideObjectDescription>, LocationHideObjectDescription> <>9__2_2; //Field offset: 0x28
		public static Func<Func`1<LocationLootNodeDescription>, LocationLootNodeDescription> <>9__3_2; //Field offset: 0x30
		public static Func<Func`1<StaticLootObjectDescription>, StaticLootObjectDescription> <>9__4_2; //Field offset: 0x38
		public static Func<Func`1<RandomLootObjectDescription>, RandomLootObjectDescription> <>9__5_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal LocationHideObjectDescription <TryReadLazy>b__2_2(Func<LocationHideObjectDescription> value1) { }

		internal LocationLootNodeDescription <TryReadLazy>b__3_2(Func<LocationLootNodeDescription> value1) { }

		internal StaticLootObjectDescription <TryReadLazy>b__4_2(Func<StaticLootObjectDescription> value1) { }

		internal RandomLootObjectDescription <TryReadLazy>b__5_2(Func<RandomLootObjectDescription> value1) { }

		internal void <WriteLocationLootableObjectGroupDescription>b__0_0(IBinaryWriteStream stream1, LocationHideObjectDescription value1) { }

		internal void <WriteLocationLootableObjectGroupDescription>b__0_1(IBinaryWriteStream stream1, LocationLootNodeDescription value1) { }

		internal void <WriteLocationLootableObjectGroupDescription>b__0_2(IBinaryWriteStream stream1, StaticLootObjectDescription value1) { }

		internal void <WriteLocationLootableObjectGroupDescription>b__0_3(IBinaryWriteStream stream1, RandomLootObjectDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationHideObjectDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationHideObjectDescription>& value1) { }

		internal IReadOnlyList<LocationHideObjectDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationLootNodeDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationLootNodeDescription>& value1) { }

		internal IReadOnlyList<LocationLootNodeDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjectDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<StaticLootObjectDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<StaticLootObjectDescription>& value1) { }

		internal IReadOnlyList<StaticLootObjectDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjectDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<RandomLootObjectDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<RandomLootObjectDescription>& value1) { }

		internal IReadOnlyList<RandomLootObjectDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList`1<LocationHideObjectDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList`1<LocationLootNodeDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjectDescriptionEnum, out Lazy<IReadOnlyList`1<StaticLootObjectDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjectDescriptionEnum, out Lazy<IReadOnlyList`1<RandomLootObjectDescription>>& value0) { }

	[Extension]
	public static bool TryReadLocationLootableObjectGroupDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, ReadOnlyEnum<RandomLootObjectDescription> RandomLootObjectDescriptionEnum, ReadOnlyEnum<StaticLootObjectDescription> StaticLootObjectDescriptionEnum, out LocationLootableObjectGroupDescription value0) { }

	[Extension]
	public static void WriteLocationLootableObjectGroupDescription(IBinaryWriteStream stream0, LocationLootableObjectGroupDescription value) { }

}

