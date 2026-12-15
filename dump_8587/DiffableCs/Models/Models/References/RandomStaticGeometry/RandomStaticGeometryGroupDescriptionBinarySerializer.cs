namespace Models.References.RandomStaticGeometry;

[Extension]
public static class RandomStaticGeometryGroupDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RandomStaticGeometryGroupItemDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<RandomStaticGeometryGroupItemDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRandomStaticGeometryGroupDescription>b__1_0(IBinaryReadStream stream1, out RandomStaticGeometryGroupItemDescription value1) { }

		internal void <WriteRandomStaticGeometryGroupDescription>b__0_0(IBinaryWriteStream stream1, RandomStaticGeometryGroupItemDescription value1) { }

	}


	[Extension]
	public static bool TryReadRandomStaticGeometryGroupDescription(IBinaryReadStream stream0, out RandomStaticGeometryGroupDescription value0) { }

	[Extension]
	public static void WriteRandomStaticGeometryGroupDescription(IBinaryWriteStream stream0, RandomStaticGeometryGroupDescription value) { }

}

