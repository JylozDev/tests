namespace Models.References.Realm;

[Extension]
public static class RealmVersionedDescriptionValuesBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RealmVersionedDescriptionValue> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <WriteRealmVersionedDescriptionValues>b__0_0(IBinaryWriteStream stream1, RealmVersionedDescriptionValue value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<CargoDescription> CargoDescriptionEnum; //Field offset: 0x18
		public ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum; //Field offset: 0x20
		public ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum; //Field offset: 0x28
		public ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum; //Field offset: 0x30
		public ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum; //Field offset: 0x38
		public ReadOnlyEnum<LocationDescription> LocationDescriptionEnum; //Field offset: 0x40
		public ReadOnlyEnum<SectorDescription> SectorDescriptionEnum; //Field offset: 0x48
		public ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum; //Field offset: 0x50
		public ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum; //Field offset: 0x58
		public ReadOnlyEnum<TierDescription> TierDescriptionEnum; //Field offset: 0x60
		public ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum; //Field offset: 0x68

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadRealmVersionedDescriptionValues>b__0(IBinaryReadStream stream1, out RealmVersionedDescriptionValue value1) { }

	}


	[Extension]
	public static bool TryReadRealmVersionedDescriptionValues(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<InventoryItemsPriceDescription> InventoryItemsPriceDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, ReadOnlyEnum<SettlementBuildingDescription> SettlementBuildingDescriptionEnum, ReadOnlyEnum<SettlementDescription> SettlementDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out RealmVersionedDescriptionValues value0) { }

	[Extension]
	public static void WriteRealmVersionedDescriptionValues(IBinaryWriteStream stream0, RealmVersionedDescriptionValues value) { }

}

