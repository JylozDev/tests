namespace Models.References.Location;

[Extension]
public static class LocationCopPointDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OrientedPoint> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<OrientedPoint> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationCopPointDescription>b__1_0(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal bool <TryReadLocationCopPointDescription>b__1_1(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationCopPointDescription>b__0_0(IBinaryWriteStream stream1, OrientedPoint value1) { }

		internal void <WriteLocationCopPointDescription>b__0_1(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationCopPointDescription(IBinaryReadStream stream0, out LocationCopPointDescription value0) { }

	[Extension]
	public static void WriteLocationCopPointDescription(IBinaryWriteStream stream0, LocationCopPointDescription value) { }

}

