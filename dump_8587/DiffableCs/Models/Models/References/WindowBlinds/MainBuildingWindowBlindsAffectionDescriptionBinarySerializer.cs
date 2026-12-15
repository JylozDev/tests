namespace Models.References.WindowBlinds;

[Extension]
public static class MainBuildingWindowBlindsAffectionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<MainBuildingDoorSlotDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<Int32> <>9__1_0; //Field offset: 0x18
		public static Func<Func`1<MainBuildingDoorSlotDescription>, MainBuildingDoorSlotDescription> <>9__2_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal MainBuildingDoorSlotDescription <TryReadLazy>b__2_2(Func<MainBuildingDoorSlotDescription> value1) { }

		internal bool <TryReadMainBuildingWindowBlindsAffectionDescription>b__1_0(IBinaryReadStream stream1, out int value1) { }

		internal void <WriteMainBuildingWindowBlindsAffectionDescription>b__0_0(IBinaryWriteStream stream1, MainBuildingDoorSlotDescription value1) { }

		internal void <WriteMainBuildingWindowBlindsAffectionDescription>b__0_1(IBinaryWriteStream stream1, int value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<MainBuildingDoorSlotDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<MainBuildingDoorSlotDescription>& value1) { }

		internal IReadOnlyList<MainBuildingDoorSlotDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, out Lazy<IReadOnlyList`1<MainBuildingDoorSlotDescription>>& value0) { }

	[Extension]
	public static bool TryReadMainBuildingWindowBlindsAffectionDescription(IBinaryReadStream stream0, ReadOnlyEnum<MainBuildingDoorSlotDescription> MainBuildingDoorSlotDescriptionEnum, out MainBuildingWindowBlindsAffectionDescription value0) { }

	[Extension]
	public static void WriteMainBuildingWindowBlindsAffectionDescription(IBinaryWriteStream stream0, MainBuildingWindowBlindsAffectionDescription value) { }

}

