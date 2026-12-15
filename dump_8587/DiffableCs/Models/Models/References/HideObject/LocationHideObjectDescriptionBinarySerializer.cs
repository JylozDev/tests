namespace Models.References.HideObject;

[Extension]
public static class LocationHideObjectDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationHideObjectDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationHideObjectDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationHideObjectDescription(IBinaryReadStream stream0, ReadOnlyEnum<HideObjectDescription> HideObjectDescriptionEnum, out LocationHideObjectDescription value0) { }

	[Extension]
	public static void WriteLocationHideObjectDescription(IBinaryWriteStream stream0, LocationHideObjectDescription value) { }

}

