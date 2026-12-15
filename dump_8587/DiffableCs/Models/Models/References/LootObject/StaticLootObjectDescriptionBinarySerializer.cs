namespace Models.References.LootObject;

[Extension]
public static class StaticLootObjectDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadStaticLootObjectDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteStaticLootObjectDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadStaticLootObjectDescription(IBinaryReadStream stream0, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootObjectItemDescription> LootObjectItemDescriptionEnum, out StaticLootObjectDescription value0) { }

	[Extension]
	public static void WriteStaticLootObjectDescription(IBinaryWriteStream stream0, StaticLootObjectDescription value) { }

}

