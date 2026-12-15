namespace Models.References.Container;

[Extension]
public static class ContainerDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CumulativeItemTypeDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<Int32> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<CumulativeItemTypeDescription>, CumulativeItemTypeDescription> <>9__2_3; //Field offset: 0x20
		public static Func<Int32, Int32> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out int value1) { }

		internal CumulativeItemTypeDescription <TryReadLazy>b__2_3(Func<CumulativeItemTypeDescription> key1) { }

		internal int <TryReadLazy>b__2_4(int value1) { }

		internal void <WriteContainerDescription>b__0_0(IBinaryWriteStream stream1, CumulativeItemTypeDescription key1) { }

		internal void <WriteContainerDescription>b__0_1(IBinaryWriteStream stream1, int value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<CumulativeItemTypeDescription>, Int32> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CumulativeItemTypeDescription>& key1) { }

		internal IReadOnlyDictionary<CumulativeItemTypeDescription, Int32> <TryReadLazy>b__2() { }

	}


	[Extension]
	public static bool TryReadContainerDescription(IBinaryReadStream stream0, ReadOnlyEnum<ContainerDrillDescription> ContainerDrillDescriptionEnum, ReadOnlyEnum<ContainerTypeDescription> ContainerTypeDescriptionEnum, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, out ContainerDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CumulativeItemTypeDescription> CumulativeItemTypeDescriptionEnum, out Lazy<IReadOnlyDictionary`2<CumulativeItemTypeDescription, Int32>>& value0) { }

	[Extension]
	public static void WriteContainerDescription(IBinaryWriteStream stream0, ContainerDescription value) { }

}

