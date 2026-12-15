namespace Models.References.Location.LocationVehiclesSpawnPoints;

[Extension]
public static class LocationVehicleSpawnDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationVehicleSpawnPointDescription> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteLocationVehicleSpawnDescription>b__0_0(IBinaryWriteStream stream1, LocationVehicleSpawnPointDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPointDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadLocationVehicleSpawnDescription>b__0(IBinaryReadStream stream1, out LocationVehicleSpawnPointDescription value1) { }

	}


	[Extension]
	public static bool TryReadLocationVehicleSpawnDescription(IBinaryReadStream stream0, ReadOnlyEnum<VehicleSpawnPointDescription> VehicleSpawnPointDescriptionEnum, out LocationVehicleSpawnDescription value0) { }

	[Extension]
	public static void WriteLocationVehicleSpawnDescription(IBinaryWriteStream stream0, LocationVehicleSpawnDescription value) { }

}

