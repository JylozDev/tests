namespace Models.References.CargoProductionWorkbench;

[Extension]
public static class CargoProductionWorkbenchDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Vector3> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<OBB> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> <>9__0_2; //Field offset: 0x18
		public static ItemReadDelegate<Vector3> <>9__1_0; //Field offset: 0x20
		public static ItemReadDelegate<OBB> <>9__1_1; //Field offset: 0x28
		public static Func<Func`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> <>9__2_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCargoProductionWorkbenchDescription>b__1_0(IBinaryReadStream stream1, out Vector3 value1) { }

		internal bool <TryReadCargoProductionWorkbenchDescription>b__1_1(IBinaryReadStream stream1, out OBB value1) { }

		internal CargoProductionWorkbenchResultWeightsUpgradeSlotDescription <TryReadLazy>b__2_2(Func<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> value1) { }

		internal void <WriteCargoProductionWorkbenchDescription>b__0_0(IBinaryWriteStream stream1, Vector3 value1) { }

		internal void <WriteCargoProductionWorkbenchDescription>b__0_1(IBinaryWriteStream stream1, OBB value1) { }

		internal void <WriteCargoProductionWorkbenchDescription>b__0_2(IBinaryWriteStream stream1, CargoProductionWorkbenchResultWeightsUpgradeSlotDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>& value1) { }

		internal IReadOnlyList<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCargoProductionWorkbenchDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, out CargoProductionWorkbenchDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription> CargoProductionWorkbenchResultWeightsUpgradeSlotDescriptionEnum, out Lazy<IReadOnlyList`1<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>>& value0) { }

	[Extension]
	public static void WriteCargoProductionWorkbenchDescription(IBinaryWriteStream stream0, CargoProductionWorkbenchDescription value) { }

}

