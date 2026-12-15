namespace Models.References.PoliceBadgeRepository;

[Extension]
public static class LocationPoliceBadgeRepositoryDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationPoliceBadgeRepositoryDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationPoliceBadgeRepositoryDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationPoliceBadgeRepositoryDescription(IBinaryReadStream stream0, out LocationPoliceBadgeRepositoryDescription value0) { }

	[Extension]
	public static void WriteLocationPoliceBadgeRepositoryDescription(IBinaryWriteStream stream0, LocationPoliceBadgeRepositoryDescription value) { }

}

