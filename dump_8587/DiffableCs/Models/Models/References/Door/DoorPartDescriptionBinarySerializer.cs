namespace Models.References.Door;

[Extension]
public static class DoorPartDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<DoorColliderDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<DoorBreakableColliderDescription> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<DoorColliderDescription> <>9__1_0; //Field offset: 0x18
		public static Func<Func`1<DoorBreakableColliderDescription>, DoorBreakableColliderDescription> <>9__2_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadDoorPartDescription>b__1_0(IBinaryReadStream stream1, out DoorColliderDescription value1) { }

		internal DoorBreakableColliderDescription <TryReadLazy>b__2_2(Func<DoorBreakableColliderDescription> value1) { }

		internal void <WriteDoorPartDescription>b__0_0(IBinaryWriteStream stream1, DoorColliderDescription value1) { }

		internal void <WriteDoorPartDescription>b__0_1(IBinaryWriteStream stream1, DoorBreakableColliderDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<DoorBreakableColliderDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<DoorBreakableColliderDescription>& value1) { }

		internal IReadOnlyList<DoorBreakableColliderDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadDoorPartDescription(IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out DoorPartDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<DoorBreakableColliderDescription> DoorBreakableColliderDescriptionEnum, out Lazy<IReadOnlyList`1<DoorBreakableColliderDescription>>& value0) { }

	[Extension]
	public static void WriteDoorPartDescription(IBinaryWriteStream stream0, DoorPartDescription value) { }

}

