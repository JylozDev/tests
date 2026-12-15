namespace Models.References.Cop;

[Extension]
public static class LocationCopRewardBoxDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationCopRewardBoxDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationCopRewardBoxDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationCopRewardBoxDescription(IBinaryReadStream stream0, out LocationCopRewardBoxDescription value0) { }

	[Extension]
	public static void WriteLocationCopRewardBoxDescription(IBinaryWriteStream stream0, LocationCopRewardBoxDescription value) { }

}

