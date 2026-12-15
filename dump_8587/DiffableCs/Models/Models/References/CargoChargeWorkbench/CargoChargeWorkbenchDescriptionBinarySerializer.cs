namespace Models.References.CargoChargeWorkbench;

[Extension]
public static class CargoChargeWorkbenchDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x18
		public static Func<Func`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>, CargoChargeWorkbenchSpeedupUpgradeSlotDescription> <>9__2_2; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoChargeWorkbenchDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal CargoChargeWorkbenchSpeedupUpgradeSlotDescription <TryReadLazy>b__2_2(Func<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> value1) { }

		internal void <WriteCargoChargeWorkbenchDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

		internal void <WriteCargoChargeWorkbenchDescription>b__0_1(IBinaryWriteStream stream1, CargoChargeWorkbenchSpeedupUpgradeSlotDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlotDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>& value1) { }

		internal IReadOnlyList<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCargoChargeWorkbenchDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlotDescriptionEnum, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoChargeWorkbenchDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchSpeedupUpgradeSlotDescription> CargoChargeWorkbenchSpeedupUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList`1<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>>& value0) { }

	[Extension]
	public static void WriteCargoChargeWorkbenchDescription(IBinaryWriteStream stream0, CargoChargeWorkbenchDescription value) { }

}

