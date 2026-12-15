namespace Models.References.Cargo;

[BinarySerializable]
public class CargoInventoryConfig
{
	[CompilerGenerated]
	private readonly ReadOnlyEnum<CargoInventorySlotDescription> <LargestCargoInventorySlots>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CargoInventoryDescription <ShelvingMaxSlots>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CargoInventoryDescription <VehicleLoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CargoInventoryDescription <VehicleTrunk>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CargoInventoryDescription <BuilderLootPage>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CargoInventoryDescription <ChargeWorkbench>k__BackingField; //Field offset: 0x38

	public CargoInventoryDescription BuilderLootPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription ChargeWorkbench
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReadOnlyEnum<CargoInventorySlotDescription> LargestCargoInventorySlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription ShelvingMaxSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription VehicleLoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryDescription VehicleTrunk
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoInventoryConfig(ReadOnlyEnum<CargoInventorySlotDescription> largestCargoInventorySlots, CargoInventoryDescription shelvingMaxSlots, CargoInventoryDescription vehicleLoot, CargoInventoryDescription vehicleTrunk, CargoInventoryDescription builderLootPage, CargoInventoryDescription chargeWorkbench) { }

	[CompilerGenerated]
	public CargoInventoryDescription get_BuilderLootPage() { }

	[CompilerGenerated]
	public CargoInventoryDescription get_ChargeWorkbench() { }

	[CompilerGenerated]
	public ReadOnlyEnum<CargoInventorySlotDescription> get_LargestCargoInventorySlots() { }

	[CompilerGenerated]
	public CargoInventoryDescription get_ShelvingMaxSlots() { }

	[CompilerGenerated]
	public CargoInventoryDescription get_VehicleLoot() { }

	[CompilerGenerated]
	public CargoInventoryDescription get_VehicleTrunk() { }

}

