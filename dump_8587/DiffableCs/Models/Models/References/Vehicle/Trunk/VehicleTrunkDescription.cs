namespace Models.References.Vehicle.Trunk;

public abstract class VehicleTrunkDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<InventoryCellsSizeDescription> <InventoryFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryDescription <CargoInventory>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<VehicleTrunkInventorySettingsDescription> <InventorySettingsFunc>k__BackingField; //Field offset: 0x30

	public CargoInventoryDescription CargoInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryCellsSizeDescription Inventory
	{
		 get { } //Length: 37
	}

	public Func<InventoryCellsSizeDescription> InventoryFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTrunkInventorySettingsDescription InventorySettings
	{
		 get { } //Length: 37
	}

	public Func<VehicleTrunkInventorySettingsDescription> InventorySettingsFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTrunkDescription(string id, int index, Func<InventoryCellsSizeDescription> inventoryFunc, CargoInventoryDescription cargoInventory, Func<VehicleTrunkInventorySettingsDescription> inventorySettingsFunc) { }

	[CompilerGenerated]
	public CargoInventoryDescription get_CargoInventory() { }

	public InventoryCellsSizeDescription get_Inventory() { }

	[CompilerGenerated]
	public Func<InventoryCellsSizeDescription> get_InventoryFunc() { }

	public VehicleTrunkInventorySettingsDescription get_InventorySettings() { }

	[CompilerGenerated]
	public Func<VehicleTrunkInventorySettingsDescription> get_InventorySettingsFunc() { }

}

