namespace Models.References.Door;

[Extension]
public static class DoorDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SwingDoorPartDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<SlideDoorPartDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<DoorBreakableColliderDescription> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <WriteDoorDescription>b__0_0(IBinaryWriteStream stream1, SwingDoorPartDescription value1) { }

		internal void <WriteDoorDescription>b__0_1(IBinaryWriteStream stream1, SlideDoorPartDescription value1) { }

		internal void <WriteDoorDescription>b__0_2(IBinaryWriteStream stream1, DoorBreakableColliderDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Enum<DoorBreakableColliderDescription> breakableColliders; //Field offset: 0x10
		public ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum; //Field offset: 0x18

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadDoorDescription>b__0(IBinaryReadStream stream1, out SwingDoorPartDescription value1) { }

		internal bool <TryReadDoorDescription>b__1(IBinaryReadStream stream1, out SlideDoorPartDescription value1) { }

		internal bool <TryReadDoorDescription>b__2(IBinaryReadStream stream1, out DoorBreakableColliderDescription value1) { }

	}


	[Extension]
	public static bool TryReadDoorDescription(IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderDescription> BreakableColliderDescriptionEnum, out DoorDescription value0) { }

	[Extension]
	public static void WriteDoorDescription(IBinaryWriteStream stream0, DoorDescription value) { }

}

