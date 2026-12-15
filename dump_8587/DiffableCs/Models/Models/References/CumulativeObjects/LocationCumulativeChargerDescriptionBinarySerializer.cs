namespace Models.References.CumulativeObjects;

[Extension]
public static class LocationCumulativeChargerDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationCumulativeChargerDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationCumulativeChargerDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationCumulativeChargerDescription(IBinaryReadStream stream0, ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargerDescriptionEnum, out LocationCumulativeChargerDescription value0) { }

	[Extension]
	public static void WriteLocationCumulativeChargerDescription(IBinaryWriteStream stream0, LocationCumulativeChargerDescription value) { }

}

