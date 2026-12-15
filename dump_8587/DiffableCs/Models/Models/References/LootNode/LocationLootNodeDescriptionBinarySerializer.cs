namespace Models.References.LootNode;

[Extension]
public static class LocationLootNodeDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationLootNodeDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationLootNodeDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationLootNodeDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootNodeDescription> LootNodeDescriptionEnum, ReadOnlyEnum<LootNodeLootDescription> LootNodeLootDescriptionEnum, out LocationLootNodeDescription value0) { }

	[Extension]
	public static void WriteLocationLootNodeDescription(IBinaryWriteStream stream0, LocationLootNodeDescription value) { }

}

