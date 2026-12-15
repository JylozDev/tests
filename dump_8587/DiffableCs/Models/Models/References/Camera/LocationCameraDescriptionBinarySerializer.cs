namespace Models.References.Camera;

[Extension]
public static class LocationCameraDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationCameraDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal void <WriteLocationCameraDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

	}


	[Extension]
	public static bool TryReadLocationCameraDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameraDescriptionEnum, out LocationCameraDescription value0) { }

	[Extension]
	public static void WriteLocationCameraDescription(IBinaryWriteStream stream0, LocationCameraDescription value) { }

}

