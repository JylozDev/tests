namespace Models.References.Realm;

[Extension]
public static class SectorNeighboursParamsBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SectorDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<SectorDescription>, SectorDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal SectorDescription <TryReadLazy>b__2_2(Func<SectorDescription> value1) { }

		internal void <WriteSectorNeighboursParams>b__0_0(IBinaryWriteStream stream1, SectorDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<SectorDescription> SectorDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<SectorDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SectorDescription>& value1) { }

		internal IReadOnlyList<SectorDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out Lazy<IReadOnlyList`1<SectorDescription>>& value0) { }

	[Extension]
	public static bool TryReadSectorNeighboursParams(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out SectorNeighboursParams value0) { }

	[Extension]
	public static void WriteSectorNeighboursParams(IBinaryWriteStream stream0, SectorNeighboursParams value) { }

}

