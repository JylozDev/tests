namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class VehicleTrunkInventorySettingsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <InventoryStartLinesCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <InventoryUpgradeSlotsCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <InventoryMaxLinesCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <CargoInventoryStartSlotsCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly int <CargoInventoryUpgradesSlotsCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <CargoInventoryMaxSlotsCount>k__BackingField; //Field offset: 0x34

	public int CargoInventoryMaxSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CargoInventoryStartSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CargoInventoryUpgradesSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int InventoryMaxLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int InventoryStartLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int InventoryUpgradeSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public VehicleTrunkInventorySettingsDescription(string id, int index, int inventoryStartLinesCount, int inventoryUpgradeSlotsCount, int inventoryMaxLinesCount, int cargoInventoryStartSlotsCount, int cargoInventoryUpgradesSlotsCount, int cargoInventoryMaxSlotsCount) { }

	[CompilerGenerated]
	public int get_CargoInventoryMaxSlotsCount() { }

	[CompilerGenerated]
	public int get_CargoInventoryStartSlotsCount() { }

	[CompilerGenerated]
	public int get_CargoInventoryUpgradesSlotsCount() { }

	[CompilerGenerated]
	public int get_InventoryMaxLinesCount() { }

	[CompilerGenerated]
	public int get_InventoryStartLinesCount() { }

	[CompilerGenerated]
	public int get_InventoryUpgradeSlotsCount() { }

}

