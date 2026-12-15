namespace Models.References.PointOfInterest;

[Extension]
public static class LocationPointOfInterestDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x18
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__2_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal PlayerRoleDescription <TryReadLazy>b__2_2(Func<PlayerRoleDescription> value1) { }

		internal bool <TryReadLocationPointOfInterestDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationPointOfInterestDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

		internal void <WriteLocationPointOfInterestDescription>b__0_1(IBinaryWriteStream stream1, PlayerRoleDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum; //Field offset: 0x10
		public HashSet<Func`1<PlayerRoleDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& value1) { }

		internal HashSet<PlayerRoleDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<HashSet`1<PlayerRoleDescription>>& value0) { }

	[Extension]
	public static bool TryReadLocationPointOfInterestDescription(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, ReadOnlyEnum<PointOfInterestDescription> PointOfInterestDescriptionEnum, out LocationPointOfInterestDescription value0) { }

	[Extension]
	public static void WriteLocationPointOfInterestDescription(IBinaryWriteStream stream0, LocationPointOfInterestDescription value) { }

}

