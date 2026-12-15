namespace Models.References.Container;

[Extension]
public static class LocationBuildingGroupLootDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationContainerDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<LocationLootNodeDescription> <>9__0_1; //Field offset: 0x10
		public static Func<Func`1<LocationContainerDescription>, LocationContainerDescription> <>9__2_2; //Field offset: 0x18
		public static Func<Func`1<LocationLootNodeDescription>, LocationLootNodeDescription> <>9__3_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal LocationContainerDescription <TryReadLazy>b__2_2(Func<LocationContainerDescription> value1) { }

		internal LocationLootNodeDescription <TryReadLazy>b__3_2(Func<LocationLootNodeDescription> value1) { }

		internal void <WriteLocationBuildingGroupLootDescription>b__0_0(IBinaryWriteStream stream1, LocationContainerDescription value1) { }

		internal void <WriteLocationBuildingGroupLootDescription>b__0_1(IBinaryWriteStream stream1, LocationLootNodeDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationContainerDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationContainerDescription>& value1) { }

		internal IReadOnlyList<LocationContainerDescription> <TryReadLazy>b__1() { }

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


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, out Lazy<IReadOnlyList`1<LocationContainerDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList`1<LocationLootNodeDescription>>& value0) { }

	[Extension]
	public static bool TryReadLocationBuildingGroupLootDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out LocationBuildingGroupLootDescription value0) { }

	[Extension]
	public static void WriteLocationBuildingGroupLootDescription(IBinaryWriteStream stream0, LocationBuildingGroupLootDescription value) { }

}

