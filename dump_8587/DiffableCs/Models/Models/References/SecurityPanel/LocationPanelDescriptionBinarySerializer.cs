namespace Models.References.SecurityPanel;

[Extension]
public static class LocationPanelDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationPanelDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationPanelDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationPanelDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<SecurityPanelDescription> SecurityPanelDescriptionEnum, out LocationPanelDescription value0) { }

	[Extension]
	public static void WriteLocationPanelDescription(IBinaryWriteStream stream0, LocationPanelDescription value) { }

}

