namespace Models.References.BreakableCollider;

[Extension]
public static class BreakableColliderSetDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationBreakableColliderDescription> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteBreakableColliderSetDescription>b__0_0(IBinaryWriteStream stream1, LocationBreakableColliderDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadBreakableColliderSetDescription>b__0(IBinaryReadStream stream1, out LocationBreakableColliderDescription value1) { }

	}


	[Extension]
	public static bool TryReadBreakableColliderSetDescription(IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, out BreakableColliderSetDescription value0) { }

	[Extension]
	public static void WriteBreakableColliderSetDescription(IBinaryWriteStream stream0, BreakableColliderSetDescription value) { }

}

