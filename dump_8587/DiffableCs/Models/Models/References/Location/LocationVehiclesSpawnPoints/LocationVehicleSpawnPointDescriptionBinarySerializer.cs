namespace Models.References.Location.LocationVehiclesSpawnPoints;

[Extension]
public static class LocationVehicleSpawnPointDescriptionBinarySerializer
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

		internal bool <TryReadLocationVehicleSpawnPointDescription>b__1_0(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal bool <TryReadLocationVehicleSpawnPointDescription>b__1_1(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationVehicleSpawnPointDescription>b__0_0(IBinaryWriteStream stream1, OrientedPoint value1) { }

		internal void <WriteLocationVehicleSpawnPointDescription>b__0_1(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationVehicleSpawnPointDescription(IBinaryReadStream stream0, ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPointDescriptionEnum, out LocationVehicleSpawnPointDescription value0) { }

	[Extension]
	public static void WriteLocationVehicleSpawnPointDescription(IBinaryWriteStream stream0, LocationVehicleSpawnPointDescription value) { }

}

