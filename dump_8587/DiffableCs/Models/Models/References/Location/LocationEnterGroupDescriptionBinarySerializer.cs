namespace Models.References.Location;

[Extension]
public static class LocationEnterGroupDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationEnterPoint> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<LocationEnterPoint> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationEnterGroupDescription>b__1_0(IBinaryReadStream stream1, out LocationEnterPoint value1) { }

		internal void <WriteLocationEnterGroupDescription>b__0_0(IBinaryWriteStream stream1, LocationEnterPoint value1) { }

	}


	[Extension]
	public static bool TryReadLocationEnterGroupDescription(IBinaryReadStream stream0, out LocationEnterGroupDescription value0) { }

	[Extension]
	public static void WriteLocationEnterGroupDescription(IBinaryWriteStream stream0, LocationEnterGroupDescription value) { }

}

