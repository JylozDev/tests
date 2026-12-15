namespace Models.References.Realm;

[Extension]
public static class RealmVersionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<VendorTreeNodeWithParams> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<SectorWithParams> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<TierWithParams> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<SectorNeighboursWithParams> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<SettlementBuildingWithParams> <>9__0_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <WriteRealmVersionDescription>b__0_0(IBinaryWriteStream stream1, VendorTreeNodeWithParams value1) { }

		internal void <WriteRealmVersionDescription>b__0_1(IBinaryWriteStream stream1, SectorWithParams value1) { }

		internal void <WriteRealmVersionDescription>b__0_2(IBinaryWriteStream stream1, TierWithParams value1) { }

		internal void <WriteRealmVersionDescription>b__0_3(IBinaryWriteStream stream1, SectorNeighboursWithParams value1) { }

		internal void <WriteRealmVersionDescription>b__0_4(IBinaryWriteStream stream1, SettlementBuildingWithParams value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<TierDescription> TierDescriptionEnum; //Field offset: 0x18
		public ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum; //Field offset: 0x20
		public ReadOnlyEnum<LocationDescription> LocationDescriptionEnum; //Field offset: 0x28
		public ReadOnlyEnum<SectorDescription> SectorDescriptionEnum; //Field offset: 0x30
		public ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum; //Field offset: 0x38
		public ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum; //Field offset: 0x40
		public ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum; //Field offset: 0x48
		public ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum; //Field offset: 0x50
		public ReadOnlyEnum<CargoDescription> CargoDescriptionEnum; //Field offset: 0x58
		public ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum; //Field offset: 0x60
		public ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum; //Field offset: 0x68

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadRealmVersionDescription>b__0(IBinaryReadStream stream1, out VendorTreeNodeWithParams value1) { }

		internal bool <TryReadRealmVersionDescription>b__1(IBinaryReadStream stream1, out SectorWithParams value1) { }

		internal bool <TryReadRealmVersionDescription>b__2(IBinaryReadStream stream1, out TierWithParams value1) { }

		internal bool <TryReadRealmVersionDescription>b__3(IBinaryReadStream stream1, out SectorNeighboursWithParams value1) { }

		internal bool <TryReadRealmVersionDescription>b__4(IBinaryReadStream stream1, out SettlementBuildingWithParams value1) { }

	}


	[Extension]
	public static bool TryReadRealmVersionDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out RealmVersionDescription value0) { }

	[Extension]
	public static void WriteRealmVersionDescription(IBinaryWriteStream stream0, RealmVersionDescription value) { }

}

