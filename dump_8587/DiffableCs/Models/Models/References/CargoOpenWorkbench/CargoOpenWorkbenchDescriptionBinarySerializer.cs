namespace Models.References.CargoOpenWorkbench;

[Extension]
public static class CargoOpenWorkbenchDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> <>9__0_2; //Field offset: 0x18
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x20
		public static Func<Func`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>, CargoOpenWorkbenchAdditionalSlotUpgradeDescription> <>9__2_2; //Field offset: 0x28
		public static Func<Func`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>, CargoOpenWorkbenchSpeedupUpgradeSlotDescription> <>9__3_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoOpenWorkbenchDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal CargoOpenWorkbenchAdditionalSlotUpgradeDescription <TryReadLazy>b__2_2(Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> value1) { }

		internal CargoOpenWorkbenchSpeedupUpgradeSlotDescription <TryReadLazy>b__3_2(Func<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> value1) { }

		internal void <WriteCargoOpenWorkbenchDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

		internal void <WriteCargoOpenWorkbenchDescription>b__0_1(IBinaryWriteStream stream1, CargoOpenWorkbenchAdditionalSlotUpgradeDescription value1) { }

		internal void <WriteCargoOpenWorkbenchDescription>b__0_2(IBinaryWriteStream stream1, CargoOpenWorkbenchSpeedupUpgradeSlotDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>& value1) { }

		internal IReadOnlyList<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlotDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>& value1) { }

		internal IReadOnlyList<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCargoOpenWorkbenchDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlotDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoOpenWorkbenchDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchAdditionalSlotUpgradeDescription> CargoOpenWorkbenchAdditionalSlotUpgradeDescriptionEnum, out Lazy<IReadOnlyList`1<CargoOpenWorkbenchAdditionalSlotUpgradeDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoOpenWorkbenchSpeedupUpgradeSlotDescription> CargoOpenWorkbenchSpeedupUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList`1<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>>& value0) { }

	[Extension]
	public static void WriteCargoOpenWorkbenchDescription(IBinaryWriteStream stream0, CargoOpenWorkbenchDescription value) { }

}

