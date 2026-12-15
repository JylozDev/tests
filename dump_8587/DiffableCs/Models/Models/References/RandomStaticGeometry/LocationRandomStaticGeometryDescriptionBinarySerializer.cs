namespace Models.References.RandomStaticGeometry;

[Extension]
public static class LocationRandomStaticGeometryDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RandomStaticGeometryGroupDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<RandomStaticGeometryGroupDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationRandomStaticGeometryDescription>b__1_0(IBinaryReadStream stream1, out RandomStaticGeometryGroupDescription value1) { }

		internal void <WriteLocationRandomStaticGeometryDescription>b__0_0(IBinaryWriteStream stream1, RandomStaticGeometryGroupDescription value1) { }

	}


	[Extension]
	public static bool TryReadLocationRandomStaticGeometryDescription(IBinaryReadStream stream0, out LocationRandomStaticGeometryDescription value0) { }

	[Extension]
	public static void WriteLocationRandomStaticGeometryDescription(IBinaryWriteStream stream0, LocationRandomStaticGeometryDescription value) { }

}

