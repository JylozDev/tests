namespace Models.References.Location.LocationTraders;

[Extension]
public static class LocationNpcDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationNpcDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationNpcDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationNpcDescription(IBinaryReadStream stream0, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum, out LocationNpcDescription value0) { }

	[Extension]
	public static void WriteLocationNpcDescription(IBinaryWriteStream stream0, LocationNpcDescription value) { }

}

