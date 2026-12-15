namespace Models.References.LootObject;

[Extension]
public static class RandomLootObjectDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRandomLootObjectDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteRandomLootObjectDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadRandomLootObjectDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, out RandomLootObjectDescription value0) { }

	[Extension]
	public static void WriteRandomLootObjectDescription(IBinaryWriteStream stream0, RandomLootObjectDescription value) { }

}

